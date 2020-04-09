
Email List endpoint
===================

The Email List endpoint can be used to get a list of email connected to userIds.

.. warning:: this endpoint exist only for the ticketing api

Parameters:

``Authorization``
    your access token (Required)

Possible return code:
	- ``200 OK``
	- ``422 UnprocessableEntity``

Example
^^^^^^^

Request:
::

    POST /api/v1/User/EmailList

    Authorization: Bearer <access_token>
	
    {
        "userIds": [
            "string"
        ]
    }

Response:
::

    HTTP/1.1 200 OK
    Content-Type: application/json
	
    {
        "results": [
            {
                "userId": "string",
                "name": "string",
                "email": "string",
                "isEmailVerified": true
            }
        ]
    }

.. warning:: a 422 UnprocessableEntity will be returned if userIds array is empty