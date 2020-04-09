
Remove User to Role endpoint
============================

The Remove User to Role endpoint can be used to Remove a user from roles.

Parameters:

``userId``
    the User you wanna Remove from roles (Required)
	
``rolesToRemoveFrom``
    the list of Roles you wanna Remove the user from (Required)

``Authorization``
    your access token (Required)

Possible return code:
	- ``204 NoContent``
	- ``404 NotFound``

Example
^^^^^^^

Request:
::

    PATCH /api/v1/Admin/Update/Roles/{userId}/Remove

    Authorization: Bearer <access_token>

    {
        "rolesToRemoveFrom": [
            "string"
        ]
    }

Response:
::

    HTTP/1.1 204 Success

.. note:: a 404 Not Found will be returned if the userId does not match with any registered user