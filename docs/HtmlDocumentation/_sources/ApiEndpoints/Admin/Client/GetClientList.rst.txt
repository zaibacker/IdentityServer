
Client List endpoint
====================

The Client List endpoint can be used to get all clients registered in your id server.

Parameters:

``Authorization``
    your access token (Required)
	
Possible return code:
	- ``200 Ok``
	
Example
^^^^^^^

Request:
::

    GET /api/v1/Admin/Client/List

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 200 OK
    Content-Type: application/json
	
    [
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
    ]