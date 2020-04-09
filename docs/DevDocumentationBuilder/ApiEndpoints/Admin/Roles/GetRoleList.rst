
Role List endpoint
===================

The Role List endpoint can be used to get all the available Roles in your id server.

Parameters:

``Authorization``
    your access token (Required)

Possible return code:
	- ``200 Ok``

Example
^^^^^^^

Request:
::

    GET /api/v1/Admin/Roles/List

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 200 OK
    Content-Type: application/json

    [
        {
            "roleName": "string"
        }
    ]	