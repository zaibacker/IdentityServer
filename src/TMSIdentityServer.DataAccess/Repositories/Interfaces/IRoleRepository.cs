using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using TMSIdentityServer.DataAccess.ResultModel;

namespace TMSIdentityServer.DataAccess.Repositories.Interfaces
{
    public interface IRoleRepository
    {
        Task<RepertoryResult<IEnumerable<IdentityRole>>> GetRolesList(CancellationToken ct);

        Task<RepertoryResult<IdentityRole>> GetRoleByName(string roleName);

        Task<RepertoryResult<IdentityResult>> CreateRole(IdentityRole roleToCreate);

        Task<RepertoryResult<IdentityResult>> DeleteRole(IdentityRole roleToDelete);

        Task<RepertoryResult<List<string>>> GetUserInRoleIdListAsync(string roleId, CancellationToken ct);
    }
}