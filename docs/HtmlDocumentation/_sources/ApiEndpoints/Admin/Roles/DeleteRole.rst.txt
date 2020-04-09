
Delete Role endpoint
====================

The Delete Role endpoint can be used to remove a Role from your id server.

Parameters:

``Authorization``
    your access token (Required)
	
``roleToDelete``
	The name of the role you want to delete (Required)

Possible return code:
	- ``204 NoContent``
	- ``404 NotFound``
	- ``409 Conflict``

Example
^^^^^^^

Request:
::

    DELETE /api/v1/Admin/Roles/Delete

    Authorization: Bearer <access_token>

    {
        "roleToDelete": "string"
    }

Response:
::

    HTTP/1.1 204 Success
	
.. note:: a 404 Not Found will be returned if the role does not exist in your id server
.. warning:: a 409 Conflict will be returned if the role is assigned to one or more users
