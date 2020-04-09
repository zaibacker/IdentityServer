
Confirm Email endpoint
======================

The Confirm Email endpoint can be used to send an email with a confirm email link.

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

    POST /api/v1/User/Confirm

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 204 Success
