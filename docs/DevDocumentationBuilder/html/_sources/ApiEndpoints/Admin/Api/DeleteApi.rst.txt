
Delete Api endpoint
===================

The Delete Api endpoint can be used to remove an api from your id server.

Parameters:

``Authorization``
    your access token (Required)
	
``apiToDelete``
	The name of the api you want to delete (Required)

Possible return code:
	- ``204 NoContent``
	- ``404 NotFound``
	- ``409 Conflict``

Example
^^^^^^^

Request:
::

    DELETE /api/v1/Admin/Api/List

    Authorization: Bearer <access_token>

    {
        "apiToDelete": "string"
    }

Response:
::

    HTTP/1.1 204 Success

	
.. note:: a 404 Not Found will be returned if the api does not exist in your id server
.. warning:: a 409 Conflict will be returned if the api is used by a client
