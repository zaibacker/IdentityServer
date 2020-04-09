using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.RoleService;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Web.Api.Admin
{
    [Route("api/v{version:apiVersion}/Admin/Roles")]
    public class RolesController : AdminApiControllerBase
    {
        private readonly ILogger<RolesController> _logger;
        private readonly IRoleService _roleService;

        public RolesController(ILogger<RolesController> logger,
            IRoleService roleService)
        {
            _logger = logger;
            _roleService = roleService;
        }

        /// <summary>
        /// Get list of available roles
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("List")]
        [ProducesResponseType(typeof(IReadOnlyList<RoleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRoleList(CancellationToken ct)
        {
            _logger.LogInformation("[Admin] GetRoleList started");

            var getRoleListResult = await _roleService.GetRolesList(ct);

            if (getRoleListResult.IsError)
            {
                throw new ApplicationException(getRoleListResult.ErrorMessage);
            }
            else
                return Ok(getRoleListResult.Data.Select(r => new RoleResponse(r.Name)).ToList());
        }

        /// <summary>
        /// Get Role By Name
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{roleName}", Name = "GetRoleByName")]
        [ProducesResponseType(typeof(RoleResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetRoleByName([FromRoute] string roleName)
        {
            _logger.LogInformation("[Admin] GetRoleList started");

            var getRoleByNameResult = await _roleService.GetRoleByName(roleName);

            if (getRoleByNameResult.IsError)
            {
                throw new ApplicationException(getRoleByNameResult.ErrorMessage);
            }
            else if(getRoleByNameResult.IsNotFound)
            {
                _logger.LogWarning($"GetRoleByName, no role found for roleName : [{roleName}]");
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, getRoleByNameResult.ErrorMessage));
            }
            else
                return Ok(new RoleResponse(getRoleByNameResult.Data.Name));
        }

        /// <summary>
        /// Add a new role to identity server
        /// </summary>
        /// <param name="roleToCreate"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Create")]
        [ProducesResponseType(typeof(RoleResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateNewRole([FromBody] CreateRoleRequest roleToCreate)
        {
            _logger.LogInformation("[Admin] CreateNewRole started");

            var createRoleResult = await _roleService.CreateRole(roleToCreate.RoleToCreate);

            if (createRoleResult.IsError)
            {
                throw new ApplicationException(createRoleResult.ErrorMessage);
            }
            else if (createRoleResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status409Conflict, createRoleResult.ErrorMessage));
            }
            else
                return CreatedAtRoute(nameof(GetRoleByName), new { version = "1", roleName = roleToCreate.RoleToCreate },  new RoleResponse(roleToCreate.RoleToCreate));
        }

        /// <summary>
        /// Delete an existing role from identity server
        /// </summary>
        /// <param name="roleToDelete"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("Delete")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteRole([FromBody] DeleteRoleRequest roleToDelete, CancellationToken ct)
        {
            _logger.LogInformation($"[Admin] DeleteRole started for role [{roleToDelete.RoleToDelete}]");

            var deleteRoleResult = await _roleService.DeleteRole(roleToDelete.RoleToDelete, ct);

            if (deleteRoleResult.IsError)
            {
                throw new ApplicationException(deleteRoleResult.ErrorMessage);
            }
            else if (deleteRoleResult.IsNotFound)
            {
                _logger.LogWarning($"DeleteRole, no role found for roleName : [{roleToDelete.RoleToDelete}]");
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, deleteRoleResult.ErrorMessage));
            }
            else if (deleteRoleResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status409Conflict, deleteRoleResult.ErrorMessage));
            }
            else
                return NoContent();
        }
    }
}