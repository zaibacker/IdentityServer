using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Services.ClientService;
using TMSIdentityServer.Shared.Models.WebApi.RequestObject;
using TMSIdentityServer.Shared.Models.WebApi.ResponseObject;

namespace TMSIdentityServer.Web.Api.Admin
{
    [Route("api/v{version:apiVersion}/Admin/Client")]
    public class ClientController : AdminApiControllerBase
    {
        private readonly ILogger<ClientController> _logger;
        private readonly IClientService _clientService;

        public ClientController(ILogger<ClientController> logger,
            IClientService clientService)
        {
            _logger = logger;
            _clientService = clientService;
        }

        /// <summary>
        /// Get list of available clients
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("List")]
        [ProducesResponseType(typeof(IEnumerable<ClientDetailsResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetClientList(CancellationToken ct)
        {
            _logger.LogInformation("[Admin] GetClientList started");

            var getClientListResult = await _clientService.GetClientList(ct);

            if (getClientListResult.IsError)
            {
                throw new ApplicationException(getClientListResult.ErrorMessage);
            }
            else
                return Ok(getClientListResult.Data);
        }

        /// <summary>
        /// Get Client details by Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("details/{clientId}", Name = "GetClientDetailsByClientId")]
        [ProducesResponseType(typeof(ClientDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetClientDetailsByClientId([FromRoute] string clientId, CancellationToken ct)
        {
            _logger.LogInformation($"[Admin] GetClientDetailsByClientId started with clientId : [{clientId}]");

            var getClientBeClientIdResult = await _clientService.GetClientById(clientId, ct);

            if (getClientBeClientIdResult.IsError)
            {
                throw new ApplicationException(getClientBeClientIdResult.ErrorMessage);
            }
            else if (getClientBeClientIdResult.IsNotFound)
            {
                _logger.LogWarning($"GetClientDetailsByClientId, no client found in for client id : [{clientId}]");
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, getClientBeClientIdResult.ErrorMessage));
            }
            else
                return Ok(getClientBeClientIdResult.Data);
        }

        /// <summary>
        /// Update an Hybrid Client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="updateHybridClientRequest"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("Update/{clientId}/Hybrid")]
        [ProducesResponseType(typeof(ClientDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateHybridClient([FromRoute] string clientId,
            [FromBody] UpdateHybridClientRequest updateHybridClientRequest,
            CancellationToken ct)
        {
            _logger.LogInformation($"[Admin] UpdateHybridClient started with clientId : [{clientId}]");

            if (updateHybridClientRequest.DoRequestContainValues == false)
            {
                _logger.LogWarning($"[Admin] UpdateHybridClient, called for client it : [{clientId}] but no values to update were given");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, $"[Admin] UpdateHybridClient, called for client it : [{clientId}] but no values to update were given"));
            }

            var updateClientResult = await _clientService.UpdateHybridClient(clientId,
                updateHybridClientRequest.NewClientScopes,
                updateHybridClientRequest.NewRedirectionUrl, ct);

            if (updateClientResult.IsError)
            {
                throw new ApplicationException(updateClientResult.ErrorMessage);
            }
            else if (updateClientResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, updateClientResult.ErrorMessage));
            }
            else
                return Ok(updateClientResult.Data);
        }

        /// <summary>
        /// Update an Authorization code Client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="updateAuthCodeClientRequest"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("Update/{clientId}/AuthorizationCode")]
        [ProducesResponseType(typeof(ClientDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateAuthorizationCodeClient([FromRoute] string clientId,
            [FromBody] UpdateAuthorizationCodeClientRequest updateAuthCodeClientRequest,
            CancellationToken ct)
        {
            _logger.LogInformation($"[Admin] UpdateAuthorizationCodeClient started with clientId : [{clientId}]");

            if (updateAuthCodeClientRequest.DoRequestContainValues == false)
            {
                _logger.LogWarning($"[Admin] UpdateAuthorizationCodeClient, called for client it : [{clientId}] but no value were given");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, $"[Admin] UpdateAuthorizationCodeClient, called for client it : [{clientId}] but no values to update were given"));
            }

            var updateClientResult = await _clientService.UpdateAuthorizationCodeClient(clientId,
                updateAuthCodeClientRequest.NewClientScopes,
                updateAuthCodeClientRequest.NewRedirectUrls,
                updateAuthCodeClientRequest.NewPostLogoutUrls,
                updateAuthCodeClientRequest.NewCorsUrls,
                ct);

            if (updateClientResult.IsError)
            {
                throw new ApplicationException(updateClientResult.ErrorMessage);
            }
            else if (updateClientResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, updateClientResult.ErrorMessage));
            }
            else
                return Ok(updateClientResult.Data);
        }

        /// <summary>
        /// Update a Resource Owner Client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="updateResourceOwnerClientRequest"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("Update/{clientId}/ResourceOwner")]
        [ProducesResponseType(typeof(ClientDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateResourceOwnerClient([FromRoute] string clientId,
            [FromBody] UpdateResourceOwnerClientRequest updateResourceOwnerClientRequest,
            CancellationToken ct)
        {
            _logger.LogInformation($"[Admin] UpdateResourceOwnerClient started with clientId : [{clientId}]");

            if (updateResourceOwnerClientRequest.DoRequestContainValues == false)
            {
                _logger.LogWarning($"[Admin] UpdateResourceOwnerClient, called for client it : [{clientId}] but no value were given");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, $"[Admin] UpdateResourceOwnerClient, called for client it : [{clientId}] but no values to update were given"));

            }

            var updateClientResult = await _clientService.UpdateResourceOwnerClient(clientId,
                updateResourceOwnerClientRequest.NewClientScopes,
                ct);

            if (updateClientResult.IsError)
            {
                throw new ApplicationException(updateClientResult.ErrorMessage);
            }
            else if (updateClientResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, updateClientResult.ErrorMessage));
            }
            else
                return Ok(updateClientResult.Data);
        }

        /// <summary>
        /// Generate a new ClientSecret for a specific client and replace the old one
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("secret/{clientId}/replace")]
        [ProducesResponseType(typeof(GenerateNewSecretForClientResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GenerateNewClientSecretAndReplace([FromRoute] string clientId, CancellationToken ct)
        {
            _logger.LogInformation($"[Admin] GenerateNewClientSecretAndReplaceTask started with clientId : [{clientId}]");

            var generateNewSecretForClient = await _clientService.GenerateNewClientSecret(clientId, ct);

            if (generateNewSecretForClient.IsError)
            {
                throw new ApplicationException(generateNewSecretForClient.ErrorMessage);
            }
            else if (generateNewSecretForClient.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, generateNewSecretForClient.ErrorMessage));
            }
            else
                return Ok(generateNewSecretForClient.Data);
        }

        /// <summary>
        /// Create an Hybrid Client
        /// </summary>
        /// <param name="createHybridClientRequest">If client Name is not passed</param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Create/Hybrid")]
        [ProducesResponseType(typeof(ClientDetailsResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> CreateHybridClient([FromBody] CreateHybridClientRequest createHybridClientRequest,
            CancellationToken ct)
        {
            _logger.LogInformation($"[Admin] CreateHybridClient started with clientId : [{createHybridClientRequest.ClientId}]");

            if (createHybridClientRequest.DoRequestContainValues == false)
            {
                _logger.LogWarning("[Admin] CreateHybridClient, called With unprocessable parameters");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, $"[Admin] CreateHybridClient, called With unprocessable parameters"));
            }

            var createClientResult = await _clientService.CreateHybridClient(createHybridClientRequest.ClientId,
                createHybridClientRequest.GetClientName,
                createHybridClientRequest.ClientScopes,
                createHybridClientRequest.RedirectionUrl,
                ct);

            if (createClientResult.IsError)
            {
                throw new ApplicationException(createClientResult.ErrorMessage);
            }
            else if (createClientResult.IsConflict)
            {
                return Conflict(new ApiCallErrorResponse(StatusCodes.Status404NotFound, createClientResult.ErrorMessage));
            }
            else
                return CreatedAtRoute(nameof(GetClientDetailsByClientId), new { version = "1", clientId = createHybridClientRequest.ClientId }, null);
        }
        /// <summary>
        /// Create an Authorization Code Client 
        /// </summary>
        /// <param name="createAuthCodeClientRequest">If client Name is not passed</param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Create/AuthorizationCode")]
        [ProducesResponseType(typeof(ClientDetailsResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> CreateAuthorizationCodeClient([FromBody] CreateAuthorizationCodeClientRequest createAuthCodeClientRequest,
            CancellationToken ct)
        {
            _logger.LogInformation($"[Admin] CreateAuthorizationCodeClient started with clientId : [{createAuthCodeClientRequest.ClientId}]");

            if (createAuthCodeClientRequest.DoRequestContainValues == false)
            {
                _logger.LogWarning("[Admin] CreateAuthorizationCodeClient, called With unprocessable parameters");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, $"[Admin] CreateAuthorizationCodeClient, called With unprocessable parameters"));
            }

            var createAuthorizationCodeResult = await _clientService.CreateAuthorizationCodeClient(createAuthCodeClientRequest.ClientId,
                createAuthCodeClientRequest.GetClientName,
                createAuthCodeClientRequest.ClientScopes,
                createAuthCodeClientRequest.RedirectUrls,
                createAuthCodeClientRequest.PostLogoutUrls,
                createAuthCodeClientRequest.CorsUrls,
                ct);

            if (createAuthorizationCodeResult.IsError)
            {
                throw new ApplicationException(createAuthorizationCodeResult.ErrorMessage);
            }
            else if (createAuthorizationCodeResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, createAuthorizationCodeResult.ErrorMessage));
            }
            else
                return CreatedAtRoute(nameof(GetClientDetailsByClientId), new { version = "1", clientId = createAuthCodeClientRequest.ClientId }, null);

        }

        /// <summary>
        /// Create a Resource Owner Client 
        /// </summary>
        /// <param name="createResourceOwnerClientRequest">If client Name is not passed</param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Create/ResourceOwner")]
        [ProducesResponseType(typeof(ClientDetailsResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiCallErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> CreateResourceOwnerClient([FromBody] CreateResourceOwnerClientRequest createResourceOwnerClientRequest,
            CancellationToken ct)
        {
            _logger.LogInformation($"[Admin] CreateResourceOwnerClient started with clientId : [{createResourceOwnerClientRequest.ClientId}]");

            if (createResourceOwnerClientRequest.DoRequestContainValues == false)
            {
                _logger.LogWarning($"[Admin] CreateResourceOwnerClient, called With unprocessable parameters");
                return UnprocessableEntity(new ApiCallErrorResponse(StatusCodes.Status422UnprocessableEntity, $"[Admin] CreateResourceOwnerClient, called With unprocessable parameters"));

            }

            var createClientResult = await _clientService.CreateResourceClient(createResourceOwnerClientRequest.ClientId,
                createResourceOwnerClientRequest.GetClientName,
                createResourceOwnerClientRequest.ClientScopes,
                ct);

            if (createClientResult.IsError)
            {
                throw new ApplicationException(createClientResult.ErrorMessage);
            }
            else if (createClientResult.IsNotFound)
            {
                return NotFound(new ApiCallErrorResponse(StatusCodes.Status404NotFound, createClientResult.ErrorMessage));
            }
            else
                return CreatedAtRoute(nameof(GetClientDetailsByClientId), new { version = "1", clientId = createResourceOwnerClientRequest.ClientId }, null);
        }
    }
}