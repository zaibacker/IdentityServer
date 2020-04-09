using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.RoleService;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Web.ViewModels.SpecificUser;

namespace TMSIdentityServer.Web.Controller.SpecificUser
{
    [Authorize(Roles = "SuperAdmin")]
    public class SpecificUserController : WebControllerBase<SpecificUserController>
    {
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;

        public SpecificUserController(ILogger<SpecificUserController> logger,
            IRoleService roleService,
            IUserService userService)
            : base(logger)
        {
            _roleService = roleService;
            _userService = userService;
        }

        /// <summary>
        ///  display the register view
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> CreateSpecificUser(CancellationToken ct)
        {
            var roleList = await CreateRolesSelectListItems(ct);

            if (roleList == null)
                return await GoToErrorPage("CreateSpecificUser error: roll list is null", "Error when trying to get the roles list in CreateSpecificUser");

            var specificUserViewModel = new SpecificUserViewModel
            {
                RoleList = roleList
            };

            return View(specificUserViewModel);
        }

        /// <summary>
        /// Registering a new specific user
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSpecificUser(SpecificUserViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var newUserResult = await _userService.RegisterSpecificUser(model.Email, model.PhoneNumber, model.Password, model.GivenName, model.FamilyName, model.DesiredRole);

                if (newUserResult.IsOk)
                    return Redirect("~/");

                return await GoToErrorPage($"CreateSpecificUser error: {newUserResult.ErrorMessage}", "Error when trying to create a specific user in CreateSpecificUser");
            }

            var roleList = await CreateRolesSelectListItems(ct);

            if (roleList == null)
                return await GoToErrorPage("CreateSpecificUser error: roll list is null", "Error when trying to create a specific user in CreateSpecificUser");
            
            model.RoleList = roleList;

            return View(model);
        }

        private async Task<List<SelectListItem>> CreateRolesSelectListItems(CancellationToken ct)
        {
            var roleList = await _roleService.GetRolesList(ct);

            if (roleList.IsError)
            {
                _logger.LogError($"CreateSpecificUser error: {roleList.ErrorMessage}");
                return null;
            }

            var availableRoles = new List<SelectListItem>
            {
                new SelectListItem { Text = string.Empty, Value = string.Empty }
            };

            foreach (var roleItem in roleList.Data)
            {
                if (roleItem.Name != ConstantValues.SuperAdminAccount && roleItem.Name != ConstantValues.CustomerAccount)
                    availableRoles.Add(new SelectListItem { Text = roleItem.Name, Value = roleItem.Name });
            }

            return availableRoles;
        }
    }
}