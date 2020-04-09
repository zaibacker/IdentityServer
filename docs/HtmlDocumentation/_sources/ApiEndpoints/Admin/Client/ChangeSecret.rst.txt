
Change Client Secret endpoint
=============================

The Change Client Secret endpoint can be used to change the secret of a specific client.

.. warning:: the old secret won't be usable anymore after

Parameters:

``clientId``
	The client id of the client you want to replace the secret (Required)

``Authorization``
    your access token (Required)

Possible return code:
	- ``200 Ok``
	- ``404 NotFound``
	
Example
^^^^^^^

Request:
::

    PATCH /api/v1/Admin/Client/secret/{clientId}/replace

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 200 OK
    Content-Type: application/json

    {
        "clientId": "string",
        "clientSecret": "string"
    }
		
.. note:: a 404 Not Found will be returned if the client does not exist