
Client endpoint
===============

The Client endpoint can be used to get the details for one client registered in your id server.

Parameters:

``clientId``
	The client id of the client you want to get details (Required)

``Authorization``
    your access token (Required)

Possible return code:
	- ``200 Ok``
	- ``404 NotFound``
	
Example
^^^^^^^

Request:
::

    GET /api/v1/Admin/Client/details/{clientId}

    Authorization: Bearer <access_token>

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