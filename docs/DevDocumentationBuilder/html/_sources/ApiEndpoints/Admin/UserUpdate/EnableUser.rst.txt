
Enable User endpoint
====================

The Enable User endpoint can be used to Enable a user, allowing him/her to login with your id server.

Parameters:

``userId``
    the User you wanna enable (Required)

``Authorization``
    your access token (Required)

Possible return code:
	- ``204 NoContent``
	- ``404 NotFound``

Example
^^^^^^^

Request:
::

    PATCH /api/v1/Admin/Update/EnableUser/{userId}

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 204 Success

.. note:: a 404 Not Found will be returned if the userId does not match with any registered user