
Get User Infos endpoint
=======================

The User Infos endpoint can be used to get a specific registered user informations.

Parameters:

``userId``
    the user you wanna get info for (Required)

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

    GET /api/v1/Admin/User/{userId}

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 200 OK
    Content-Type: application/json

    {
        "userId": "string",
        "userName": "string",
        "givenName": "string",
        "familyName": "string",
        "phone": "string",
        "email": "string",
        "confirmedEmail": true
    }

.. note:: The return object might change depending on your id server requirements
.. note:: a 404 Not Found will be returned if the api does not exist
.. warning:: a 422 Unprocessable Entity will be returned if userId is null or empty