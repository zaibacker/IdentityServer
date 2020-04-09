using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using TMSIdentityServer.Shared.Models.ResultObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Services.RoleService
{
    public interface IRoleService
    {
        Task<ServiceResult<IEnumerable<Role>>> GetRolesList(CancellationToken ct);

        Task<ServiceResult<Role>> GetRoleByName(string roleName);

        Task<ServiceResult<IdentityResult>> CreateRole(string roleName);

        Task<ServiceResult<IdentityResult>> DeleteRole(string roleName, CancellationToken ct);

        Task<ServiceResult<UserRoleListResult>> GetUserListOfRole(string userId, CancellationToken ct);
    }
}