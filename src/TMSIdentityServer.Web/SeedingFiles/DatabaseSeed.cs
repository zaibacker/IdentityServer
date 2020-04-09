using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using IdentityServer4.EntityFramework.DbContexts;
using IdentityServer4.EntityFramework.Mappers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.DataAccess;
using TMSIdentityServer.Shared.Mapper;
using TMSIdentityServer.Shared.Models.CsvImportModel;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Web.SeedingFiles.SeedingValues;

namespace TMSIdentityServer.Web.SeedingFiles
{
    //This class is used for the first initialization of the db in a new project
    public static class DatabaseSeed
    {
        //todo if you need to create a new migration because you updated the user table
        //delete the migration fold in DataAccess project and run 
        //Add-Migration <Migration Name> -c ApplicationDbContext -Project TMSIdentityServer.DataAccess -StartupProject TMSIdentityServer.Web

        //ToDo if you want to populate the userDb manually run otherwise this class will do it for you
        //Update-Database -c ApplicationDbContext
        public static async Task SeedingDb(IApplicationBuilder app, IWebHostEnvironment hostEnv, ILogger logger)
        {
            using var serviceScope = app.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope();

            logger.LogInformation("Starting migration for PersistedGrantDbContext");
            await SeedPersistedGrantDb(serviceScope);

            logger.LogInformation("Starting migration for ConfigurationDbContext");
            await SeedConfigurationDb(logger, serviceScope);

            logger.LogInformation("Starting migration for User database (ApplicationDbContext)");
            await SeedUserDb(logger, serviceScope);

            //todo only do this if any part of the postal mail is required for the project
            logger.LogInformation("Starting migration for Postal address database (PostalAddressDbContext)");
            await SeedPostalAddressDb(logger, hostEnv, serviceScope);
        }

        private static async Task SeedPersistedGrantDb(IServiceScope serviceScope)
        {
            var grantDbContext = serviceScope.ServiceProvider.GetRequiredService<PersistedGrantDbContext>();

            await grantDbContext.Database.MigrateAsync();
        }

        private static async Task SeedConfigurationDb(ILogger logger, IServiceScope serviceScope)
        {
            var configurationDbContext = serviceScope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();

            await configurationDbContext.Database.MigrateAsync();

            if (configurationDbContext.IdentityResources.Any() == false)
            {
                logger.LogInformation("Seeding IdentityResources");

                foreach (var resource in IdentityResourcesSeeding.SeedingList)
                {
                    configurationDbContext.IdentityResources.Add(resource.ToEntity());
                }

                await configurationDbContext.SaveChangesAsync();
            }

            if (configurationDbContext.ApiResources.Any() == false)
            {
                logger.LogInformation("Seeding ApiResources");

                foreach (var resource in ApiResourcesSeeding.SeedingList)
                {
                    await configurationDbContext.ApiResources.AddAsync(resource.ToEntity());
                }
                await configurationDbContext.SaveChangesAsync();
            }
        }

        private static async Task SeedUserDb(ILogger logger, IServiceScope serviceScope)
        {
            var userContext = serviceScope.ServiceProvider.GetService<ApplicationDbContext>();

            await userContext.Database.MigrateAsync();

            var roleStore = new RoleStore<IdentityRole>(userContext);

            if (userContext.Roles.Any() == false)
            {
                logger.LogInformation("Seeding Roles");

                foreach (var role in RoleSeeding.SeedingList)
                {
                    var result = await roleStore.CreateAsync(role);

                    if (result.Succeeded == false)
                        throw new ApplicationException();
                }

                await userContext.SaveChangesAsync();
            }

            if (userContext.Users.Any() == false)
            {
                logger.LogInformation("Seeding Admin Users");

                foreach (var user in UserSeeding.UserToSeed)
                {
                    var password = new PasswordHasher<ApplicationUser>();
                    var hashed = password.HashPassword(user.Key, "D2S7EHs:");
                    user.Key.PasswordHash = hashed;

                    var userStore = new UserStore<ApplicationUser>(userContext);
                    var result = await userStore.CreateAsync(user.Key);

                    if (result.Succeeded == false)
                        throw new ApplicationException();

                    await userContext.SaveChangesAsync();

                    var savedUser = await userStore.GetUserIdAsync(userContext.Users.Single(u => u.UserName == user.Key.UserName));

                    await userContext.UserRoles.AddAsync(new IdentityUserRole<string>
                    {
                        UserId = savedUser,
                        RoleId = await roleStore.GetRoleIdAsync(userContext.Roles.Single(r => r.Name == user.Value))
                    });
                }
                await userContext.SaveChangesAsync();
            }
        }

        private static async Task SeedPostalAddressDb(ILogger logger, IWebHostEnvironment hostEnv,
            IServiceScope serviceScope)
        {
            var postalAddressContext = serviceScope.ServiceProvider.GetService<PostalAddressDbContext>();

            await postalAddressContext.Database.MigrateAsync();

            if (postalAddressContext.Prefectures.Any() == false)
            {
                using (var reader = new StreamReader($@"{hostEnv.ContentRootPath}\SeedingFiles\SeedingValues\CsvImportFiles\prefectures.csv"))
                {
                    using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                    var prefectureRecords = csv.GetRecords<PrefectureToImport>().ToList();

                    var prefectureEntities = prefectureRecords.Select(PrefectureMapper.SeedingMap).ToList();

                    logger.LogInformation("Seeding Prefectures");
                    await postalAddressContext.Prefectures.AddRangeAsync(prefectureEntities);
                }

                await postalAddressContext.SaveChangesAsync();
            }

            if (postalAddressContext.Cities.Any() == false)
            {
                using (var reader = new StreamReader($@"{hostEnv.ContentRootPath}\SeedingFiles\SeedingValues\CsvImportFiles\cities.csv"))
                {
                    using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                    var cityRecords = csv.GetRecords<CityToImport>().ToList();

                    var cityEntities = cityRecords.Select(c
                        => CityMapper.SeedingMap(c, postalAddressContext.Prefectures.Single(p => p.PrefectureCode == c.PrefCode))).ToList();

                    logger.LogInformation("Seeding Cities");
                    await postalAddressContext.Cities.AddRangeAsync(cityEntities);
                }

                await postalAddressContext.SaveChangesAsync();
            }

            if (postalAddressContext.Towns.Any() == false)
            {
                using var reader = new StreamReader($@"{hostEnv.ContentRootPath}\SeedingFiles\SeedingValues\CsvImportFiles\towns.csv");
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                var townsRecords = csv.GetRecords<TownToImport>().ToList();

                var cityList = postalAddressContext.Cities.ToList();

                foreach (var city in cityList)
                {
                    logger.LogInformation($"Seeding Towns with city code : {city.CityCode}");

                    var townEntities = townsRecords
                        .Where(tr => tr.CityCode == city.CityCode)
                        .Select(t
                        => TownMapper.SeedingMap(t, city)).ToList();

                    await postalAddressContext.Towns.AddRangeAsync(townEntities);

                    await postalAddressContext.SaveChangesAsync();
                }
            }
        }
    }
}
