using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TMSIdentityServer.DataAccess.DbQueries;
using TMSIdentityServer.DataAccess.Repositories.Interfaces;
using TMSIdentityServer.DataAccess.ResultModel;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.DataAccess.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleRepository(RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<RepertoryResult<IEnumerable<IdentityRole>>> GetRolesList(CancellationToken ct)
        {
            try
            {
                var roleList = await _roleManager.Roles.ToListAsync(ct);

                return RepertoryResult<IEnumerable<IdentityRole>>.Ok(roleList.Where(r => r.Name != ConstantValues.SuperAdminAccount));
            }
            catch (Exception e)
            {
                return RepertoryResult<IEnumerable<IdentityRole>>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IdentityRole>> GetRoleByName(string roleName)
        {
            try
            {
                
                var role = await _roleManager.FindByNameAsync(roleName);

                if (role == null)
                    return RepertoryResult<IdentityRole>.NotFound($"GetRoleByName, Couldn't find the role : [{roleName}]");

                return RepertoryResult<IdentityRole>.Ok(role);
            }
            catch (Exception e)
            {
                return RepertoryResult<IdentityRole>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IdentityResult>> CreateRole(IdentityRole roleToCreate)
        {
            try
            {
                var createRoleResult = await _roleManager.CreateAsync(roleToCreate);

                if (createRoleResult.Succeeded == false)
                    return RepertoryResult<IdentityResult>.Error(createRoleResult.Errors.ToString());

                return RepertoryResult<IdentityResult>.Ok(createRoleResult);
            }
            catch (Exception e)
            {
                return RepertoryResult<IdentityResult>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<IdentityResult>> DeleteRole(IdentityRole roleToDelete)
        {
            try
            {
                var deleteRoleResult = await _roleManager.DeleteAsync(roleToDelete);

                if (deleteRoleResult.Succeeded == false)
                    return RepertoryResult<IdentityResult>.Error(deleteRoleResult.Errors.ToString());

                return RepertoryResult<IdentityResult>.Ok(deleteRoleResult);
            }
            catch (Exception e)
            {
                return RepertoryResult<IdentityResult>.Error(e, e.Message);
            }
        }

        public async Task<RepertoryResult<List<string>>> GetUserInRoleIdListAsync(string roleId, CancellationToken ct)
        {
            try
            {
                var userInRoleIdList = await _context.UserRoles
                    .GetUserInRoleIdList(roleId)
                    .ToListAsync(ct);

                if (userInRoleIdList.Any() == false)
                    return RepertoryResult<List<string>>.NotFound($"no User are assigned to the role id : [{roleId}]");

                return RepertoryResult<List<string>>.Ok(userInRoleIdList);
            }
            catch (Exception e)
            {
                return RepertoryResult<List<string>>.Error(e, e.Message);
            }
        }
    }
}
