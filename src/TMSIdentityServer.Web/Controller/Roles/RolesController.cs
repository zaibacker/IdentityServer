using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.Helpers.Pagination;
using TMSIdentityServer.Services.RoleService;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Shared.Enum;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;
using TMSIdentityServer.Web.ViewModels.Roles;

namespace TMSIdentityServer.Web.Controller.Roles
{
    [Authorize(Roles = "SuperAdmin")]
    public class RolesController : WebControllerBase<RolesController>
    {
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;

        public RolesController(ILogger<RolesController> logger,
            IRoleService roleService,
            IUserService userService)
        : base(logger)
        {
            _roleService = roleService;
            _userService = userService;
        }

        [HttpGet]
        public IActionResult RolesManagement()
            => View();

        [HttpGet]
        public IActionResult Create()
            => View(new RolesModelView());

        [HttpGet]
        public async Task<IActionResult> Delete(CancellationToken ct)
        {
            var roleList = await _roleService.GetRolesList(ct);

            if (roleList.IsOk)
                return View(roleList.Data);

            return await GoToErrorPage(roleList.ErrorMessage, roleList.ErrorMessage);
        }

        public async Task<IActionResult> Create(RolesModelView role)
        {
            var checkRole = await _roleService.GetRoleByName(role.RoleName);

            if (checkRole.IsError)
                return await GoToErrorPage(checkRole.ErrorMessage, checkRole.ErrorMessage);

            if (checkRole.IsNotFound)
            {
                var result = await _roleService.CreateRole(role.RoleName);

                if (result.IsOk)
                    return RedirectToAction("RolesManagement");
            }

            return View(role);
        }

        public async Task<IActionResult> DeleteByRoleName(string roleName, CancellationToken ct)
        {

            var result = await _roleService.DeleteRole(roleName, ct);

            if (result.IsOk)
                return RedirectToAction("RolesManagement");
            
            return await GoToErrorPage($"RoleManagement, DeleteByRoleName error: {result.ErrorMessage}, value: {roleName}", "Something want wrong and we couldn't delete the role");
        }


        [HttpGet]
        public async Task<IActionResult> Manage(CancellationToken ct, int pageNumber = 1, string searchValue = null)
        {
            if (string.IsNullOrEmpty(searchValue) == false)
            {
                var searchPages = await SearchUser(searchValue, ct, pageNumber);

                return View("UserRoleManagement", new UserRoleManagementModelView { Pages = searchPages, SearchValue = searchValue });
            }
            var pages = await GetPages(pageNumber);

            return View("UserRoleManagement", new UserRoleManagementModelView { Pages = pages });
        }

        [HttpGet]
        public async Task<IActionResult> SearchUserManagement(UserRoleManagementModelView model, CancellationToken ct)
        {
            var paged = await SearchUser(model.SearchValue, ct);

            if (paged.TotalCount == 0)
                return await Manage(ct);

            return View("UserRoleManagement", new UserRoleManagementModelView { Pages = paged, SearchValue = model.SearchValue });
        }

        [HttpGet]
        public async Task<IActionResult> UserRoles(string userId, int pageNumber, CancellationToken ct)
        {
            var userLostOfRoleResult = await _roleService.GetUserListOfRole(userId, ct);

            if (userLostOfRoleResult.IsOk == false)
                return await GoToErrorPage($"RoleManagement, UserRoles error: {userLostOfRoleResult.ErrorMessage}", "We couldn't find this user, please contact the dev team");

            return View(new UserRolesViewModel { UserName = userLostOfRoleResult.Data.UserName, ListOfRoles = userLostOfRoleResult.Data.UserRoleList, PageNumber = pageNumber });
        }

        public async Task<IActionResult> UpdateUserRoles(UserRolesViewModel userRolesModel, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var updateUserRoleResult = await _userService.UpdateUserRole(userRolesModel.UserName, userRolesModel.GetRoleAsList);

                if (updateUserRoleResult.IsOk)
                    return View("UserRoleManagement", new UserRoleManagementModelView { Pages = await GetPages(userRolesModel.PageNumber) });
                
                return await GoToErrorPage(updateUserRoleResult.ErrorMessage, updateUserRoleResult.ErrorMessage);
            }
            
            var rolesList = await _roleService.GetRolesList(ct);

            if (rolesList.IsOk == false) 
                return await GoToErrorPage($"RoleManagement, UpdateUserRoles error: {rolesList.ErrorMessage}", "Something want wrong and we couldn't delete the role");

            userRolesModel.ListOfRoles = userRolesModel.GetListOfAvailableRoles(rolesList.Data);

            return View("UserRoles", userRolesModel);
        }

        private async Task<PagedList<UserSearchInfos>> GetPages(int pageNumber)
        {
            var listUser = new List<UserSearchInfos>();

            var userList = await _userService.GetUserList();

            foreach (var user in userList.Data)
            {
                if (user.UserName == ConstantValues.SuperAdminAccount)
                    continue;

                listUser.Add(UserSearchInfos.RoleManagementCreate(user.UserName, user.Id, user.Email, user.PhoneNumber));
            }

            listUser = listUser.OrderBy(x => x.UserName).ToList();

            var paged = PagedList<UserSearchInfos>.Create(listUser, pageNumber, ConstantValues.NumberPerPage, "~/Role/Manage?");

            return paged;
        }

        private async Task<PagedList<UserSearchInfos>> SearchUser(string searchValue, CancellationToken ct, int pageNumber = 1)
        {
            var searchResult = await _userService.SearchUser(searchValue.Split(" "), ct, pageNumber, "~/Role/Manage?", AuthorizationWeight.SuperAdmin);

            if (searchResult.IsOk)
                return searchResult.Data;

            _logger.LogError($"RoleManagement, SearchUser for roles, error: {searchResult.ErrorMessage}");
            return PagedList<UserSearchInfos>.CreateDefault();
        }
    }
}