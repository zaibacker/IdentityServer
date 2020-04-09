using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using FakeItEasy;
using IdentityModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using Shouldly;
using TMSIdentityServer.DataAccess;
using TMSIdentityServer.DataAccess.Repositories;
using TMSIdentityServer.Services;
using TMSIdentityServer.Services.EmailService;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Models.Configurations;
using TMSIdentityServer.Shared.Models.Entities;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;
using TMSIdentityServer.Web.Api.Public;

namespace TMSIdentityServer.Web.Test.Api.Public
{
    public class UserControllerTest
    {
        private List<ApplicationUser> _users;
        private List<IdentityUserClaim<string>> _userClaims;
        private List<IdentityRole> _roles;
        private List<IdentityUserRole<string>> _userRoles;

        private ApplicationDbContext GetFakeContext(string contextName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(contextName)
                .Options;

            var context = new ApplicationDbContext(options);

            _users = new List<ApplicationUser>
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

            _userClaims = new List<IdentityUserClaim<string>>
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

            _roles = new List<IdentityRole>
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
                }
            };

            _userRoles = new List<IdentityUserRole<string>>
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

            context.Users.AddRange(_users);
            context.UserClaims.AddRange(_userClaims);
            context.Roles.AddRange(_roles);
            context.UserRoles.AddRange(_userRoles);
            context.SaveChanges();
            return context;
        }

        private static UserManager<TUser> TestUserManager<TUser>(IUserStore<TUser> store) where TUser : class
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

        private UserController GetFakeUserController(ApplicationDbContext context)
        {
            var userControllerLogger = A.Fake<ILogger<UserController>>();
            var userServiceLogger = A.Fake<ILogger<UserService>>();
            var email = A.Fake<IEmailService>();

            var urlHelper = A.Fake<IUrlHelper>();

            A.CallTo(() => email.SendEmailAsync(A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull())).Returns(ServiceResultNoData.Ok());

            A.CallTo(() => email.SendEmailAsync(A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNotNull(),
                A<string>.That.IsNull())).Returns(ServiceResultNoData.Error("url cannot be null"));

            var userManagerFake = TestUserManager(new UserStore<ApplicationUser>(context));

            return new UserController(userControllerLogger,
                new UserService(new UserRepository(userManagerFake, context), 
                    userServiceLogger,
                    email,
                    new SendGridConfig {
                        ConfirmEmailToken = "ConfirmEmailToken",
                        ResetPasswordTemplateId = "ResetPasswordTemplateId",
                        SendGridApiKey = "ResetPasswordTemplateId"
                    }))
            {
                Url = urlHelper,
                ControllerContext =
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(new ClaimsIdentity(new List<Claim>
                        {
                            new Claim(JwtClaimTypes.Subject, _users.First().Id)
                        })),
                        Request = {Scheme = "https"}
                    }
                }
            };
        }
        
        [Test]
        public async Task ResetPasswordAsync_NoInput_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeContext("ResetPasswordAsync");
            var userController = GetFakeUserController(context);

            //Act
            var result = await userController.ResetPasswordAsync();

            // Assert
            result.ShouldNotBeNull();
            (result as NoContentResult).ShouldNotBeNull();
            (result as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);
        }

        [Test]
        public async Task SendConfirmUserEmailAsync_NoInput_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeContext("SendConfirmUserEmailAsync");
            var userController = GetFakeUserController(context);

            //Act
            var result = await userController.SendConfirmUserEmailAsync();

            // Assert
            result.ShouldNotBeNull();
            (result as NoContentResult).ShouldNotBeNull();
            (result as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);
        }

        [Test]
        public async Task GetEmailListByUserIdListAsync_listOfIds_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeContext("GetEmailListByUserIdListAsync");
            var userController = GetFakeUserController(context);
            var request = new GetUserEmailListRequest
            {
                UserIds = _users.Select(x => x.Id).ToList()
            };

            //Act
            var result = await userController.GetEmailListByUserIdListAsync(request);

            // Assert
            result.ShouldNotBeNull();
            (result as OkObjectResult).ShouldNotBeNull();
            (result as OkObjectResult).StatusCode.ShouldBe(StatusCodes.Status200OK);
            (result as OkObjectResult).Value.ShouldBeOfType(typeof(EmailQueryResponse));
            ((result as OkObjectResult).Value as EmailQueryResponse)?.Results.Count.ShouldBe(_users.Count);
            ((result as OkObjectResult).Value as EmailQueryResponse)?.Results.All(a =>
                _users.Any(p => p.Email == a.Email)).ShouldBe(true);
        }

        [Test]
        public async Task ChangeUserEmail_NewEmail_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeContext("ChangeUserEmail");
            var userController = GetFakeUserController(context);
            var validEmail = new ChangeUserEmailRequest
            {
                NewEmail = "newEmail@new.test"
            };

            var notValidEmail = new ChangeUserEmailRequest
            {
                NewEmail = _users.Last().Email
            };

            //Act
            var validResult = await userController.ChangeUserEmail(validEmail);
            var notValidResult = await userController.ChangeUserEmail(notValidEmail);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as NoContentResult).ShouldNotBeNull();
            (validResult as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);

            notValidResult.ShouldNotBeNull();
            (notValidResult as ConflictObjectResult).ShouldNotBeNull();
            (notValidResult as ConflictObjectResult).StatusCode.ShouldBe(StatusCodes.Status409Conflict);
        }

        [Test]
        public async Task ChangeUserDetails_NewInfos_ReturnSuccess()
        {
            //Arrange
            await using var context = GetFakeContext("ChangeUserDetails");
            var userController = GetFakeUserController(context);
            var validEmail = new UpdateUserInfosRequest
            {
                GivenName = "Unit",
                FamilyName = "Test"
            };

            var notValidEmail = new UpdateUserInfosRequest();

            //Act
            var validResult = await userController.ChangeUserDetails(validEmail);
            var notValidResult = await userController.ChangeUserDetails(notValidEmail);

            // Assert
            validResult.ShouldNotBeNull();
            (validResult as NoContentResult).ShouldNotBeNull();
            (validResult as NoContentResult).StatusCode.ShouldBe(StatusCodes.Status204NoContent);

            notValidResult.ShouldNotBeNull();
            (notValidResult as UnprocessableEntityObjectResult).ShouldNotBeNull();
            (notValidResult as UnprocessableEntityObjectResult).StatusCode.ShouldBe(StatusCodes.Status422UnprocessableEntity);
        }
    }
}
