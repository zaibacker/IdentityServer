
Get role endpoint
=================

The Role endpoint can be used to get a specific Role registered in your id server.

Parameters:

``roleName``
    the role you wanna get infos for (Required)

``Authorization``
    your access token (Required)

Possible return code:
	- ``200 Ok``
	- ``404 NotFound``
	
Example
^^^^^^^

Request:
::

    GET /api/v1/Admin/Roles/{roleName}

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 200 OK
    Content-Type: application/json

    {
        "roleName": "string"
    }
	
.. note:: a 404 Not Found will be returned if the Role does not exist