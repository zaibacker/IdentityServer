using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Mapper;
using TMSIdentityServer.Shared.Models.ResultObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Services.RoleService
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepertory;
        private readonly IUserService _userService;
        private readonly ILogger<RoleService> _logger;

        public RoleService(IRoleRepository roleRepertory,
            IUserService userService,
            ILogger<RoleService> logger)
        {
            _roleRepertory = roleRepertory;
            _userService = userService;
            _logger = logger;
        }

        public async Task<ServiceResult<IEnumerable<Role>>> GetRolesList(CancellationToken ct)
        {
            var getRoleListResult = await _roleRepertory.GetRolesList(ct);

            if (getRoleListResult.IsError)
                _logger.LogError($"GetRolesList, an error happened : {getRoleListResult.ErrorMessage}");

            return ServiceResult<IEnumerable<Role>>.FromRepositoryActionResult(getRoleListResult,
                () => getRoleListResult.Entity.Select(RoleMapper.Map).ToList());
        }

        public async Task<ServiceResult<Role>> GetRoleByName(string roleName)
        {
            var getRoleResult = await _roleRepertory.GetRoleByName(roleName);

            if (getRoleResult.IsError)
                _logger.LogError($"GetRoleByName, an error happened : [{getRoleResult.ErrorMessage}]");

            return ServiceResult<Role>.FromRepositoryActionResult(getRoleResult,
                () => RoleMapper.Map(getRoleResult.Entity));
        }

        public async Task<ServiceResult<IdentityResult>> CreateRole(string roleName)
        {
            var doRoleExistResult = await _roleRepertory.GetRoleByName(roleName);

            if (doRoleExistResult.IsError)
            {
                _logger.LogError($"CreateRole: failed to create the new role [{roleName}], error : [{doRoleExistResult.ErrorMessage}]");
                return ServiceResult<IdentityResult>.Error(doRoleExistResult.ErrorMessage);
            }
            else if (doRoleExistResult.IsOk)
            {
                _logger.LogWarning($"CreateRole: tried to created the role : [{roleName}] but it already exist");
                return ServiceResult<IdentityResult>.Conflict("role already exist");
            }
            else
            {
                var newRole = new IdentityRole(roleName)
                {
                    NormalizedName = roleName.ToUpper()
                };

                var createRoleResult = await _roleRepertory.CreateRole(newRole);

                if (createRoleResult.IsError)
                    _logger.LogError($"CreateRole: failed to create the new role [{roleName}], error : [{createRoleResult.ErrorMessage}]");

                return ServiceResult<IdentityResult>.FromRepositoryActionResult(createRoleResult);
            }
        }

        public async Task<ServiceResult<IdentityResult>> DeleteRole(string roleName, CancellationToken ct)
        {
            var doRoleExistResult = await _roleRepertory.GetRoleByName(roleName);

            if (doRoleExistResult.IsError)
            {
                _logger.LogError($"DeleteRole: failed to create the new role [{roleName}], error : [{doRoleExistResult.ErrorMessage}]");
                return ServiceResult<IdentityResult>.Error(doRoleExistResult.ErrorMessage);
            }
            else if (doRoleExistResult.IsNotFound)
            {
                _logger.LogWarning($"DeleteRole: tried to delete role [{roleName}] but it does not exist");
                return ServiceResult<IdentityResult>.NotFound(doRoleExistResult.ErrorMessage);
            }

            var isRoleInUseResult = await _roleRepertory.GetUserInRoleIdListAsync(doRoleExistResult.Entity.Id, ct);

            if (isRoleInUseResult.IsError)
            {
                _logger.LogError($"DeleteRole: an error happened in GetUserInRoleIdListAsync : [{isRoleInUseResult.ErrorMessage}], for roleId : [{doRoleExistResult.Entity.Id}]");
            }
            else if (isRoleInUseResult.IsOk)
            {
                _logger.LogWarning($"DeleteRole, tried to delete role : [{roleName}], but this role is assigned to : [{isRoleInUseResult.Entity.Count}] users");
                return ServiceResult<IdentityResult>.Conflict($"tried to delete role : [{roleName}], but this role is assigned to : [{isRoleInUseResult.Entity.Count}] users");
            }

            var deleteRoleResult = await _roleRepertory.DeleteRole(doRoleExistResult.Entity);

            if (deleteRoleResult.IsError)
                _logger.LogError($"DeleteRole: failed to delete the role [{roleName}] error : [{deleteRoleResult.ErrorMessage}]");

            return ServiceResult<IdentityResult>.FromRepositoryActionResult(deleteRoleResult);
        }

        public async Task<ServiceResult<UserRoleListResult>> GetUserListOfRole(string userId, CancellationToken ct)
        {
            var user = await _userService.GetUserById(userId);

            if (user.IsNotFound)
            {
                _logger.LogWarning($"GetUserListOfRole, a not found happened in GetUserById for userId : [{userId}]");
                return ServiceResult<UserRoleListResult>.Error("We couldn't find this user, please contact the dev team");
            }
            if (user.IsError)
            {
                _logger.LogError($"GetUserListOfRole, an error happened in GetUserById : [{user.ErrorMessage}] for userId : [{userId}]");
                return ServiceResult<UserRoleListResult>.Error("An Error Happened please check the logs");
            }

            var userRoles = await _userService.GetUserRoles(user.Data);

            if (userRoles.IsError)
            {
                _logger.LogError($"GetUserListOfRole, an error happened in GetUserRoles : [{userRoles.ErrorMessage}]");
                return ServiceResult<UserRoleListResult>.Error("We couldn't retrieve the role list, please contact the dev team");
            }

            var getUserRolesResult = await GetRolesList(ct);

            if (getUserRolesResult.IsError)
            {
                _logger.LogError($"GetUserListOfRole, an error happened in GetRolesList : [{getUserRolesResult.ErrorMessage}]");
                return ServiceResult<UserRoleListResult>.Error("We couldn't retrieve the role list, please contact the dev team");
            }

            var availableRoles = getUserRolesResult.Data.Select(roleItem => new SelectListItem
            {
                Text = roleItem.Name,
                Value = roleItem.Name,
                Selected = userRoles.Data.Contains(roleItem.Name)
            }).ToList();

            return ServiceResult<UserRoleListResult>.Ok(new UserRoleListResult(availableRoles, user.Data.UserName));
        }
    }
}
