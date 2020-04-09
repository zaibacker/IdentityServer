
Get Scope endpoint
==================

The Scope endpoint can be used to get a specific api scope registered in your id server.

Parameters:

``apiName``
    the api you wanna get info for (Required)

``Authorization``
    your access token (Required)

Possible return code:
	- ``200 Ok``
	- ``404 NotFound``

Example
^^^^^^^

Request:
::

    GET /api/v1/Admin/Api/{apiName}

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 200 OK
    Content-Type: application/json

    {
        "apiName": "string",
        "apiDisplayName": "string"
    }
	
.. note:: a 404 Not Found will be returned if the api does not exist