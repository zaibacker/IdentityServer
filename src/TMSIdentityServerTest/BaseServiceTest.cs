using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FakeItEasy;
using IdentityModel;
using IdentityServer4.EntityFramework.DbContexts;
using IdentityServer4.EntityFramework.Entities;
using IdentityServer4.EntityFramework.Mappers;
using IdentityServer4.EntityFramework.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using TMSIdentityServer.DataAccess;
using TMSIdentityServer.Shared.Models.Configurations;
using TMSIdentityServer.Shared.Models.Entities;
using ClientEntity = IdentityServer4.EntityFramework.Entities.Client;
using Client = IdentityServer4.Models.Client;

namespace TMSIdentityServer.Services.Test
{
    public class BaseServiceTest
    {
        protected List<ApplicationUser> Users;
        protected List<IdentityUserClaim<string>> UserClaims;
        protected List<IdentityRole> Roles;
        protected List<IdentityUserRole<string>> UserRoles;
        protected List<Prefecture> Prefecture;
        protected List<City> City;
        protected List<ClientEntity> ClientList;
        protected List<ApiResource> ApiList;
        protected readonly PasswordGeneratorConfig PasswordGeneratorConfig = new PasswordGeneratorConfig
        {
            PasswordLength = 32,
            NumberOfNonAlphanumericCharacters = 16
        };


        protected ApplicationDbContext GetFakeUserContext(string contextName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(contextName)
                .Options;

            var context = new ApplicationDbContext(options);

            Users = new List<ApplicationUser>
            {
                new ApplicationUser
                {
                    Id = "1",
                    UserName = "user1@user1.net", NormalizedUserName = "user1@user1.net".ToUpper(),
                    Email = "user1@user1.net", NormalizedEmail = "user1@user1.net".ToUpper(),
                    EmailConfirmed = false,
                    PhoneNumber = "0000000000", IsEnable = true,
                    PasswordHash = "originalPassword", LockoutEnabled = true
                },
                new ApplicationUser
                {
                    Id = "2",
                    UserName = "user2@user2.net", NormalizedUserName = "user2@user2.net".ToUpper(),
                    Email = "user2@user2.net",  NormalizedEmail = "user2@user2.net".ToUpper(),
                    EmailConfirmed = false,
                    PhoneNumber = "0000000000", IsEnable = true,
                    PasswordHash = "originalPassword", LockoutEnabled = true
                },
                new ApplicationUser
                {
                    Id = "3",
                    UserName = "user3@user3.net", NormalizedUserName = "user3@user3.net".ToUpper(),
                    Email = "user3@user3.net", NormalizedEmail = "user3@user3.net".ToUpper(),
                    EmailConfirmed = false,
                    PhoneNumber = "0000000000", IsEnable = true,
                    PasswordHash = "originalPassword", LockoutEnabled = true
                }
            };

            UserClaims = new List<IdentityUserClaim<string>>
            {
                new IdentityUserClaim<string>
                {
                    Id = 1, ClaimValue = "test",
                    ClaimType = JwtClaimTypes.Name, UserId = "1"
                },
                new IdentityUserClaim<string>
                {
                    Id = 2, ClaimValue = "000000000",
                    ClaimType = JwtClaimTypes.PhoneNumber, UserId = "1"
                },
                new IdentityUserClaim<string>
                {
                    Id = 3, ClaimValue = "test",
                    ClaimType = JwtClaimTypes.Name, UserId = "2"
                },
                new IdentityUserClaim<string>
                {
                    Id = 4, ClaimValue = "test",
                    ClaimType = JwtClaimTypes.Name, UserId = "3"
                }
            };

            Roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Name = "Customer",
                    NormalizedName = "Customer".ToUpper(),
                    Id = "1"
                },
                new IdentityRole
                {
                    Name = "Tester",
                    NormalizedName = "Tester".ToUpper(),
                    Id = "2"
                },
                new IdentityRole
                {
                    Name = "ToDelete",
                    NormalizedName = "ToDelete".ToUpper(),
                    Id = "3"
                }
            };

            UserRoles = new List<IdentityUserRole<string>>
            {
                new IdentityUserRole<string>
                {
                    UserId = "1",
                    RoleId = "1"
                },
                new IdentityUserRole<string>
                {
                    UserId = "1",
                    RoleId = "2"
                },
                new IdentityUserRole<string>
                {
                    UserId = "2",
                    RoleId = "1"
                },
                new IdentityUserRole<string>
                {
                    UserId = "3",
                    RoleId = "1"
                },
            };


            context.Users.AddRange(Users);
            context.UserClaims.AddRange(UserClaims);
            context.Roles.AddRange(Roles);
            context.UserRoles.AddRange(UserRoles);
            context.SaveChanges();
            return context;
        }

        protected static UserManager<TUser> TestUserManager<TUser>(IUserStore<TUser> store) where TUser : class
        {
            var userType = typeof(TUser);
            var dataProtectionProviderType = typeof(DataProtectorTokenProvider<>).MakeGenericType(userType);
            var phoneNumberProviderType = typeof(PhoneNumberTokenProvider<>).MakeGenericType(userType);
            var emailTokenProviderType = typeof(EmailTokenProvider<>).MakeGenericType(userType);
            var authenticatorProviderType = typeof(AuthenticatorTokenProvider<>).MakeGenericType(userType);

            var options = new Mock<IOptions<IdentityOptions>>();
            var idOptions = new IdentityOptions
            {
                Lockout = { AllowedForNewUsers = false },
                Tokens = new TokenOptions
                {
                    AuthenticatorIssuer = TokenOptions.DefaultProvider,
                    AuthenticatorTokenProvider = TokenOptions.DefaultProvider,
                    ChangeEmailTokenProvider = TokenOptions.DefaultProvider,
                    ChangePhoneNumberTokenProvider = TokenOptions.DefaultProvider,
                    EmailConfirmationTokenProvider = TokenOptions.DefaultProvider,
                    PasswordResetTokenProvider = TokenOptions.DefaultProvider,
                    ProviderMap = new Dictionary<string, TokenProviderDescriptor>
                    {
                        {TokenOptions.DefaultProvider, new TokenProviderDescriptor(dataProtectionProviderType)},
                        {TokenOptions.DefaultPhoneProvider, new TokenProviderDescriptor(phoneNumberProviderType)},
                        {TokenOptions.DefaultEmailProvider, new TokenProviderDescriptor(emailTokenProviderType)},
                        {TokenOptions.DefaultAuthenticatorProvider, new TokenProviderDescriptor(authenticatorProviderType)},
                    }
                },
                Password = new PasswordOptions
                {
                    RequireDigit = true,
                    RequiredLength = 6,
                    RequireNonAlphanumeric = false,
                    RequireUppercase = true,
                    RequireLowercase = false
                },
                User = new UserOptions
                {
                    RequireUniqueEmail = true
                }
            };
            options.Setup(o => o.Value).Returns(idOptions);
            var userValidators = new List<IUserValidator<TUser>>();
            var validator = new Mock<IUserValidator<TUser>>();
            userValidators.Add(validator.Object);
            var pwdValidators = new List<PasswordValidator<TUser>>
            {
                new PasswordValidator<TUser>()
            };

            var userManager = new UserManager<TUser>(store, options.Object, new PasswordHasher<TUser>(),
                userValidators, pwdValidators, new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(), null,
                new Mock<ILogger<UserManager<TUser>>>().Object);
            var toto = A.Fake<IUserTwoFactorTokenProvider<TUser>>();

            A.CallTo(() => toto.GenerateAsync(A<string>.Ignored, A<UserManager<TUser>>.Ignored, A<TUser>.Ignored)).Returns("123345456");
            A.CallTo(() => toto.ValidateAsync(A<string>.Ignored, A<string>.Ignored, A<UserManager<TUser>>.Ignored, A<TUser>.Ignored)).Returns(true);
            userManager.RegisterTokenProvider(TokenOptions.DefaultProvider,
                toto);

            validator.Setup(v => v.ValidateAsync(userManager, It.IsAny<TUser>()))
                .Returns(Task.FromResult(IdentityResult.Success)).Verifiable();
            return userManager;
        }

        protected PostalAddressDbContext GetFakePostalMailContext(string contextName)
        {
            var options = new DbContextOptionsBuilder<PostalAddressDbContext>()
                .UseInMemoryDatabase(contextName)
                .Options;

            var context = new PostalAddressDbContext(options);

            Prefecture = new List<Prefecture>
            {
                new Prefecture {PrefectureCode = 1, PrefectureName = "kanto"},
                new Prefecture {PrefectureCode = 2, PrefectureName = "ghalar"},
                new Prefecture {PrefectureCode = 3, PrefectureName = "fukuhoka"},
                new Prefecture {PrefectureCode = 4, PrefectureName = "izu"}
            };

            City = new List<City>
            {
                new City {CityName = "kanagawa", CityCode = 1, Prefecture = Prefecture.First()},
                new City {CityName = "tokyo", CityCode = 2, Prefecture = Prefecture.First()},
                new City {CityName = "test", CityCode = 3, Prefecture = Prefecture.Single(p => p.PrefectureCode == 2)},
                new City
                {
                    CityName = "chiba", CityCode = 4, Prefecture = Prefecture.Single(p => p.PrefectureCode == 3)
                },
                new City
                {
                    CityName = "hokkaido", CityCode = 5, Prefecture = Prefecture.Single(p => p.PrefectureCode == 4)
                }
            };
            context.Prefectures.AddRange(Prefecture);
            context.Cities.AddRange(City);
            context.SaveChanges();

            return context;
        }

        protected ConfigurationDbContext GetFakeConfigContextContext(string contextName)
        {
            var options = new DbContextOptionsBuilder<ConfigurationDbContext>()
                .UseInMemoryDatabase(contextName)
                .Options;

            var context = new ConfigurationDbContext(options, new ConfigurationStoreOptions());

            var scopeUsedByClient = new List<string>
            {
                "TestApi2",
                "TestApi4",
                "TestApi5"
            };

            ApiList = new List<ApiResource>
            {
                new ApiResource { Name = "TestApi1", DisplayName = "TestApi1" },
                new ApiResource { Name = "TestApi2", DisplayName = "TestApi2" },
                new ApiResource { Name = "TestApi3", DisplayName = "TestApi3" },
                new ApiResource { Name = "TestApi4", DisplayName = "TestApi4" },
                new ApiResource { Name = "TestApi5", DisplayName = "TestApi5" }
            };

            ClientList = new List<ClientEntity>
            {
                new Client {ClientId = "TestClient1", AllowedScopes = scopeUsedByClient, Enabled = true}.ToEntity(),
                new Client {ClientId = "TestClient2", AllowedScopes = scopeUsedByClient, Enabled = true}.ToEntity(),
                new Client {ClientId = "TestClient3", AllowedScopes = scopeUsedByClient, Enabled = true}.ToEntity(),
                new Client {ClientId = "TestClient4", AllowedScopes = scopeUsedByClient, Enabled = true}.ToEntity(),
                new Client {ClientId = "TestClient5", AllowedScopes = scopeUsedByClient, Enabled = false}.ToEntity(),
            };

            context.Clients.AddRange(ClientList);
            context.ApiResources.AddRange(ApiList);
            context.SaveChanges();

            return context;
        }
    }
}
