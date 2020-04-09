using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.ApiService;
using TMSIdentityServer.Services.ClientService;
using TMSIdentityServer.Shared;
using TMSIdentityServer.Web.ViewModels.Client;
using ClientIsModel = IdentityServer4.Models.Client;

namespace TMSIdentityServer.Web.Controller.Client
{
    [Authorize(Roles = "SuperAdmin")]
    public class ClientController : WebControllerBase<ClientController>
    {
        private readonly IClientService _clientService;
        private readonly IApiService _apiService;

        public ClientController(ILogger<ClientController> logger,
                                       IClientService clientService,
                                       IApiService apiService)
        : base(logger)
        {
            _clientService = clientService;
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult ClientManagement()
            => View();

        [HttpGet]
        public async Task<IActionResult> CreateHybridClient(CancellationToken ct)
        {
            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"CreateHybridClient error : {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage} ,An error occured, please contact a dev");

            var selectListApi = apiResourcesList.Data.Select(api => new SelectListItem
            {
                Value = api,
                Text = api
            }).ToList();

            return View(new HybridClientViewModel { ListOfAvailableScopes = selectListApi, ClientUrl = new List<SelectListItem>() });
        }

        [HttpGet]
        public async Task<IActionResult> CreateAuthorizationCodeClient(CancellationToken ct)
        {
            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"CreateAuthorizationCodeClient error : {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage} , An error occured, please contact a dev");

            var selectListApi = apiResourcesList.Data.Select(apiInfos => new SelectListItem
            {
                Value = apiInfos,
                Text = apiInfos
            }).ToList();

            return View(new AuthorizationCodeClientViewModel { ListOfAvailableScopes = selectListApi, ClientRedirectUrl = new List<SelectListItem>(), ClientPostLogoutUrl = new List<SelectListItem>(), OriginCorUrl = new List<SelectListItem>() });
        }

        [HttpGet]
        public async Task<IActionResult> CreateResourceOwnerClient(CancellationToken ct)
        {
            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"CreateResourceOwnerClient error : {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage} ,An error occured, please contact a dev");

            var selectListApi = apiResourcesList.Data.Select(api => new SelectListItem
            {
                Value = api,
                Text = api
            }).ToList();

            return View(new ResourceOwnerClientViewModel { ListOfAvailableScopes = selectListApi });
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuthorizationCodeClient(AuthorizationCodeClientViewModel clientInfos, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var authorizationCodeResult = await _clientService.CreateAuthorizationCodeClient(clientInfos.ClientId,
                    clientInfos.ClientName,
                    clientInfos.GetScopeAsList,
                    clientInfos.GetRedirectUrlsAsList,
                    clientInfos.GetPostLogoutUrlsAsList,
                    clientInfos.GetOriginCorUrlsAsList,
                    ct);

                if (authorizationCodeResult.IsError)
                    return await GoToErrorPage($"Client CreateOrUpdate Error: {authorizationCodeResult.ErrorMessage}", $"{authorizationCodeResult.ErrorMessage}, We couldn't process to the update, please contact a dev");

                return View("AuthorizationCodeClientInfo", clientInfos);
            }

            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"Client CreateOrUpdate Error: {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage}, An error occured, please contact a dev");

            clientInfos.ListOfAvailableScopes = clientInfos.GetApiListAsSelectItemList(apiResourcesList.Data);
            clientInfos.ClientRedirectUrl = clientInfos.GetRedirectUrlsAsSelectItemList;
            clientInfos.ClientPostLogoutUrl = clientInfos.GetPostLogoutUrlsAsSelectItemList;
            clientInfos.OriginCorUrl = clientInfos.GetOriginCorUrlsAsSelectItemList;

            return View(clientInfos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateResourceOwnerClient(ResourceOwnerClientViewModel clientInfos, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var createClientResult = await _clientService.CreateResourceClient(clientInfos.ClientId,
                    clientInfos.ClientName,
                    clientInfos.GetScopeAsList,
                    ct);

                if (createClientResult.IsError)
                    return await GoToErrorPage($"Client CreateOrUpdate Error: {createClientResult.ErrorMessage}", $"{createClientResult.ErrorMessage}, We couldn't process to the update, please contact a dev");

                clientInfos.ClientSecret = createClientResult.Data;
                return View("ResourceOwnerClientInfo", clientInfos);
            }

            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"Client CreateOrUpdate Error: {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage}, An error occured, please contact a dev");

            clientInfos.ListOfAvailableScopes = clientInfos.GetApiListAsSelectItemList(apiResourcesList.Data);

            return View(clientInfos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHybridClient(HybridClientViewModel hybridClientInfos, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var createClientResult = await _clientService.CreateHybridClient(hybridClientInfos.ClientId,
                    hybridClientInfos.ClientName,
                    hybridClientInfos.GetScopeAsList,
                    hybridClientInfos.GetClientUrlsAsList,
                    ct);

                if (createClientResult.IsError)
                    return await GoToErrorPage($"Client CreateOrUpdate Error: {createClientResult.ErrorMessage}", $"{createClientResult.ErrorMessage}, We couldn't process to the update, please contact a dev");

                hybridClientInfos.ClientSecret = createClientResult.Data;
                return View("HybridClientInfo", hybridClientInfos);
            }

            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"Client CreateOrUpdate Error: {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage}, An error occured, please contact a dev");

            hybridClientInfos.ListOfAvailableScopes = hybridClientInfos.GetApiListAsSelectItemList(apiResourcesList.Data);
            hybridClientInfos.ClientUrl = hybridClientInfos.GetClientUrlsAsSelectItemList;

            return View("CreateHybridClient", hybridClientInfos);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(CancellationToken ct)
        {
            var clientList = await _clientService.GetClientList(ct);

            if (clientList.IsOk)
                return View(clientList.Data);

            return await GoToErrorPage($"Delete : {clientList.ErrorMessage}", $"{clientList.ErrorMessage} , An error occured, please contact a dev");
        }

        [HttpGet]
        public async Task<IActionResult> Manage(CancellationToken ct)
        {
            var clientList = await _clientService.GetClientList(ct);

            if (clientList.IsOk)
                return View(clientList.Data);

            return await GoToErrorPage($"ClientManagement, Manage: {clientList.ErrorMessage}", $"{clientList.ErrorMessage}, An error occured, please contact a dev");
        }

        [HttpGet]
        public async Task<IActionResult> EditClient(string clientId, CancellationToken ct)
        {
            var clientToEdit = await _clientService.GetClientById(clientId, ct);

            if (clientToEdit.IsOk == false)
                return await GoToErrorPage($"Using EditClient: {clientToEdit.ErrorMessage}", $"{clientToEdit.ErrorMessage}, We couldn't process to the update please contact a dev");

            return clientToEdit.Data.Claims.SingleOrDefault(x => x.Type == "ClientType")?.Value switch
            {
                CustomJwtClaimTypes.AuthorizationCodeClient => RedirectToAction("UpdateAuthorizationCodeClient", "Client", clientToEdit.Data),

                CustomJwtClaimTypes.HybridClient => RedirectToAction("UpdateHybridClient", "Client", clientToEdit.Data),
                
                CustomJwtClaimTypes.ResourceOwnerClient => RedirectToAction("UpdateResourceOwnerClient", "Client", clientToEdit.Data),

                _ => await GoToErrorPage("Trying to edit an unknown type of client", "Trying to edit an unknown type of client")
            };
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHybridClient(ClientIsModel clientInfos, CancellationToken ct)
        {
            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"Client EditClient using GetApisNameList error: {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage}, An error occured, please contact a dev");

            var selectListApi = new List<SelectListItem>(apiResourcesList.Data.Select(apiName => new SelectListItem
            {
                Text = apiName,
                Value = apiName,
                Selected = clientInfos.AllowedScopes.Contains(apiName)
            }));

            var selectList = clientInfos.RedirectUris.Select(url => new SelectListItem { Text = url.Split(ConstantValues.OidConnectRedirectUrl)[0], Value = url.Split(ConstantValues.OidConnectRedirectUrl)[0], Selected = true }).ToList();

            var hybridClientViewModel = new HybridClientViewModel
            {
                ClientId = clientInfos.ClientId,
                ClientName = clientInfos.ClientName,
                ClientSecret = clientInfos.ClientSecrets.SingleOrDefault()?.Value,
                ClientUrl = selectList,
                ListOfAvailableScopes = selectListApi
            };

            return View(hybridClientViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateHybridClient(HybridClientViewModel hybridClientInfos, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var createClientResult = await _clientService.UpdateHybridClient(hybridClientInfos.ClientId,
                    hybridClientInfos.GetScopeAsList,
                    hybridClientInfos.GetClientUrlsAsList,
                    ct);

                if (createClientResult.IsError)
                    return await GoToErrorPage($"Client CreateOrUpdate Error: {createClientResult.ErrorMessage}", $"{createClientResult.ErrorMessage}, We couldn't process to the update, please contact a dev");

                hybridClientInfos.ClientSecret = "not changed";
                return View("HybridClientInfo", hybridClientInfos);
            }

            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"Client CreateOrUpdate Error: {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage}, An error occured, please contact a dev");

            hybridClientInfos.ListOfAvailableScopes = hybridClientInfos.GetApiListAsSelectItemList(apiResourcesList.Data);
            hybridClientInfos.ClientUrl = hybridClientInfos.GetClientUrlsAsSelectItemList;

            return View(hybridClientInfos);
        }
        
        [HttpGet]
        public async Task<IActionResult> UpdateAuthorizationCodeClient(ClientIsModel clientInfos, CancellationToken ct)
        {
            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"Client EditClient using GetApisNameList error: {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage}, An error occured, please contact a dev");

            var selectListApi = new List<SelectListItem>(apiResourcesList.Data.Select(apiName => new SelectListItem
            {
                Text = apiName,
                Value = apiName,
                Selected = clientInfos.AllowedScopes.Contains(apiName)
            }));

            var redirectUrlList = clientInfos.RedirectUris;
            var postLogoutUrlList = clientInfos.PostLogoutRedirectUris;
            var corUrlList = clientInfos.AllowedCorsOrigins;

            var authorizationCodeClientViewModel = new AuthorizationCodeClientViewModel
            {
                ClientId = clientInfos.ClientId,
                ClientName = clientInfos.ClientName,
                ClientSecret = clientInfos.ClientSecrets.SingleOrDefault()?.Value,
                ClientRedirectUrl = redirectUrlList.Select(url => new SelectListItem { Text = url, Value = url, Selected = true }).ToList(),
                ClientPostLogoutUrl = postLogoutUrlList.Select(url => new SelectListItem { Text = url, Value = url, Selected = true }).ToList(),
                OriginCorUrl = corUrlList.Select(url => new SelectListItem { Text = url, Value = url, Selected = true }).ToList(),
                ListOfAvailableScopes = selectListApi
            };

            return View(authorizationCodeClientViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAuthorizationCodeClient(AuthorizationCodeClientViewModel clientInfos, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var authorizationCodeResult = await _clientService.UpdateAuthorizationCodeClient(clientInfos.ClientId,
                    clientInfos.GetScopeAsList,
                    clientInfos.GetRedirectUrlsAsList,
                    clientInfos.GetPostLogoutUrlsAsList,
                    clientInfos.GetOriginCorUrlsAsList,
                    ct);

                if (authorizationCodeResult.IsError)
                    return await GoToErrorPage($"UpdateAuthorizationCodeClient Error: {authorizationCodeResult.ErrorMessage}", $"{authorizationCodeResult.ErrorMessage}, We couldn't process to the update, please contact a dev");

                return View("AuthorizationCodeClientInfo", clientInfos);
            }

            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"UpdateAuthorizationCodeClient Error: {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage}, An error occured, please contact a dev");

            clientInfos.ListOfAvailableScopes = clientInfos.GetApiListAsSelectItemList(apiResourcesList.Data);
            clientInfos.ClientRedirectUrl = clientInfos.GetRedirectUrlsAsSelectItemList;
            clientInfos.ClientPostLogoutUrl = clientInfos.GetPostLogoutUrlsAsSelectItemList;
            clientInfos.OriginCorUrl = clientInfos.GetOriginCorUrlsAsSelectItemList;

            return View(clientInfos);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateResourceOwnerClient(ClientIsModel clientInfos, CancellationToken ct)
        {
            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"Client EditClient using GetApisNameList error: {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage}, An error occured, please contact a dev");

            var selectListApi = new List<SelectListItem>(apiResourcesList.Data.Select(apiName => new SelectListItem
            {
                Text = apiName,
                Value = apiName,
                Selected = clientInfos.AllowedScopes.Contains(apiName)
            }));

            var resourceOwnerClientModel = new ResourceOwnerClientViewModel
            {
                ClientId = clientInfos.ClientId,
                ClientName = clientInfos.ClientName,
                ClientSecret = clientInfos.ClientSecrets.SingleOrDefault()?.Value,
                ListOfAvailableScopes = selectListApi
            };

            return View(resourceOwnerClientModel);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateResourceOwnerClient(ResourceOwnerClientViewModel clientInfos, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var updateClientResult = await _clientService.UpdateResourceOwnerClient(clientInfos.ClientId,
                    clientInfos.GetScopeAsList,
                    ct);

                if (updateClientResult.IsError)
                    return await GoToErrorPage($"Client UpdateResourceOwnerClient Error: {updateClientResult.ErrorMessage}", $"{updateClientResult.ErrorMessage}, We couldn't process to the update, please contact a dev");

                clientInfos.ClientSecret = "not changed";

                return View("ResourceOwnerClientInfo", clientInfos);
            }

            var apiResourcesList = await _apiService.GetApisNameList(ct);

            if (apiResourcesList.IsError)
                return await GoToErrorPage($"Client UpdateResourceOwnerClient Error: {apiResourcesList.ErrorMessage}", $"{apiResourcesList.ErrorMessage}, An error occured, please contact a dev");

            clientInfos.ListOfAvailableScopes = clientInfos.GetApiListAsSelectItemList(apiResourcesList.Data);

            return View(clientInfos);
        }

        public async Task<IActionResult> DeleteClientById(string clientId, CancellationToken ct)
        {
            var serviceResult = await _clientService.DeleteClientByClientId(clientId, ct);

            if (serviceResult.IsOk)
                return RedirectToAction("ClientManagement", "Client");

            return await GoToErrorPage($"Client DeleteClientById error: {serviceResult.ErrorMessage}", $"{serviceResult.ErrorMessage}, We couldn't delete the Client, please contact the dev team");
        }
    }
}