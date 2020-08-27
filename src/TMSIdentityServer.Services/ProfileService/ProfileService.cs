using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using IdentityServer4;
using IdentityServer4.Extensions;
using IdentityServer4.Models;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Models.Entities;

namespace TMSIdentityServer.Services.ProfileService
{
    public class CustomProfileService : IProfileService
    {
        private readonly IUserClaimsPrincipalFactory<ApplicationUser> _claimsFactory;
        private readonly ILogger<CustomProfileService> _logger;
        private readonly IUserService _userService;

        public CustomProfileService(IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory,
            IUserService userService,
            ILogger<CustomProfileService> logger)
        {
            _claimsFactory = claimsFactory;
            _userService = userService;
            _logger = logger;
        }

        public async Task GetProfileDataAsync(ProfileDataRequestContext context)
        {
            var sub = context.Subject.GetSubjectId();
            var user = await _userService.GetUserById(sub);

            if (user.IsOk == false)
                _logger.LogWarning($"GetProfileDataAsync Failed to get the user for id : {sub}");

            var principal = await _claimsFactory.CreateAsync(user.Data);
            var claims = principal.Claims.ToList();
            claims = claims.Where(claim => context.RequestedClaimTypes.Contains(claim.Type)).ToList();

            //todo here is were you can add specific claims or format your token if needed

            //todo add specific claims on userEndpoint call
            if (context.Caller == IdentityServerConstants.ProfileDataCallers.UserInfoEndpoint)
            {
                if(user.Data != null)
                {
                    if (string.IsNullOrEmpty(user.Data.Url) == false)
                        claims.Add(new Claim("profile_picture", user.Data.Url));
                    else
                        claims.Add(new Claim("profile_picture", "null"));

                    if (string.IsNullOrEmpty(user.Data.PokePayUserId) == false)
                        claims.Add(new Claim("pokePayUserId", user.Data.PokePayUserId));
                    else
                        claims.Add(new Claim("pokePayUserId", "null"));
                }
            }

            context.IssuedClaims = claims;
        }

        public async Task IsActiveAsync(IsActiveContext context)
        {
            var sub = context.Subject.GetSubjectId();

            var user = await _userService.GetUserById(sub);

            if (user.IsOk == false)
                _logger.LogWarning($"IsActiveAsync Failed to get the user for id : {sub}");

            context.IsActive = user.Data != null;
        }
    }
}