
Add User to Role endpoint
=========================

The Add User to Role endpoint can be used to add a user to new roles, without removing all his previous roles.

Parameters:

``userId``
    the User you wanna add to roles (Required)
	
``rolesToAddTo``
    the list of Roles you wanna add the user Into (Required)

``Authorization``
    your access token (Required)

Possible return code:
	- ``204 NoContent``
	- ``404 NotFound``

Example
^^^^^^^

Request:
::

    PATCH /api/v1/Admin/Update/Roles/{userId}/Add

    Authorization: Bearer <access_token>

    {
        "rolesToAddTo": [
            "string"
        ]
    }

Response:
::

    HTTP/1.1 204 Success

.. note:: a 404 Not Found will be returned if the userId does not match with any registered user