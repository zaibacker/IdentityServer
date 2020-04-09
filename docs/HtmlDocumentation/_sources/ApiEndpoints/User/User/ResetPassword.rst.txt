
Reset Password endpoint
=======================

The Reset Password endpoint can be used to send an email with a password reset link.

.. note:: the email will be send to the userId contained in your access_token

Parameters:

``Authorization``
    your access token (Required)

Possible return code:
	- ``204 NoContent``

Example
^^^^^^^

Request:
::

    POST /api/v1/User/Reset

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 204 Success
