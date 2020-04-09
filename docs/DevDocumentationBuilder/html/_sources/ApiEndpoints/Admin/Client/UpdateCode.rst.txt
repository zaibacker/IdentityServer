
Update Code Client endpoint
===========================

The Update Code Client endpoint can be used to update an existing hybrid client.

Parameters:

``clientId``
	The client id of the client you want to Update (Required)
	
``newClientScopes``
	The list of new scopes for your client (optional)
	
``newRedirectionUrl``
	The list of redirection URL wanted (optional)
	
``newPostLogoutUrls``
	The list of post logout URL wanted (optional)
	
``newCorsUrls``
	The list of Cors URL wanted (optional)

``Authorization``
    your access token (Required)

Possible return code:
	- ``200 Ok``
	- ``404 NotFound``
	- ``422 UnprocessableEntity``
	
Example
^^^^^^^

Request:
::

    PATCH /api/v1/Admin/Client/Update/{clientId}/code

    Authorization: Bearer <access_token>
	
    {
        "newClientScopes": [
            "string"
        ],
        "newRedirectionUrl": [
            "string"
        ],
        "newPostLogoutUrls": [
            "string"
        ],
        "newCorsUrls": [
            "string"
        ]
    }

Response:
::

    HTTP/1.1 200 OK
    Content-Type: application/json

    {
        "enabled": true,
        "clientId": "string",
        "protocolType": "string",
        "requireClientSecret": true,
        "clientName": "string",
        "accessTokenLifetime": 0,
        "allowedGrantTypes": [
            "string"
        ],
        "allowedScopes": [
            "string"
        ],
        "redirectUris": [
            "string"
        ],
        "postLogoutRedirectUris": [
            "string"
        ]
    }
		
.. note:: a 404 Not Found will be returned if the client does not exist
.. warning:: a 422 Unprocessable Entity will be returned if no new parameters are provided, at least 1 one the optional fields should be provided