
Change Email endpoint
=====================

The Change Email endpoint can be used to change a user email / userName.

.. note:: the change will happen to the account liked to the userId contained in your access_token

Parameters:

``newEmail``
    the new user email (Required)
	
``Authorization``
    your access token (Required)

Possible return code:
	- ``204 NoContent``
	- ``409 Conflict``

Example
^^^^^^^

Request:
::

    PATCH /api/v1/User/ChangeEmail

    Authorization: Bearer <access_token>
	
    {
        "newEmail": "user@example.com"
    }

Response:
::

    HTTP/1.1 204 Success
	
.. note:: 409 Conflict will be returned if the new requested email is already used by another account