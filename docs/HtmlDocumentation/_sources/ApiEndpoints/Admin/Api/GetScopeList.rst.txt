
Scope List endpoint
===================

The Scope List endpoint can be used to get all the available api's scopes registered in your id server.

Parameters:

``Authorization``
    your access token (Required)
	
Possible return code:
	- ``200 Ok``
	
Example
^^^^^^^

Request:
::

    GET /api/v1/Admin/Api/List

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 200 OK
    Content-Type: application/json

    [
        {
            "apiName": "string",
            "apiDisplayName": "string"
        }
    ]	