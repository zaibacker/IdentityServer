
Create Role endpoint
====================

The Create Role endpoint can be use to add a new Role in your id server.

Parameters:

``Authorization``
    your access token (Required)
	
``roleToCreate``
    The name of your new role (Required)
	
Possible return code:
	- ``201 Create``	
	- ``409 Conflict``

Example
^^^^^^^

Request:
::

    POST /api/v1/Admin/Roles/Create

    Authorization: Bearer <access_token>

    {
        "roleToCreate": "string"
    }

Response:
::

    HTTP/1.1 201 Created
    Content-Type: application/json

    {
        "roleName": "string"
    }
	
.. note:: a 409 Conflict will be returned if a role0 with the same name already exist