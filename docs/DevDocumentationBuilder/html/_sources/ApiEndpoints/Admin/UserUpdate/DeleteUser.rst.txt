
Delete User endpoint
====================

The Delete User endpoint can be used to delete a user from your id server.

Parameters:

``userId``
    the user you wanna delete(Required)

``Authorization``
    your access token (Required)

Possible return code:
	- ``204 NoContent``
	- ``404 NotFound``

Example
^^^^^^^

Request:
::

    DELETE /api/v1/Admin/Update/DeleteSoft/{userId}

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 204 Success

.. note:: a 404 Not Found will be returned if the userId does not match with any user

.. attention:: This will delete all the other informations but this userId wont be deleted to not create conflict with the services using it