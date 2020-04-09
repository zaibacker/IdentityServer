
Create Api endpoint
===================

The Create Api endpoint can be use to add a new Api / Scope to your id server.

Parameters:

``Authorization``
    your access token (Required)
	
``apiNameToCreate``
    The name of your new api (Required)
	
``apiDisplayNameToCreate``
    The display Name of your new api (Required)
	
``desiredRequestedUserClaims``
    The needed scope this api will use (Example: if this api need mail address in the access token to work) (optional)
	
Possible return code:
	- ``201 Created``	
	- ``409 Conflict``

Example
^^^^^^^

Request:
::

    POST /api/v1/Admin/Api/Create

    Authorization: Bearer <access_token>

    {
        "apiNameToCreate": "string",
        "apiDisplayNameToCreate": "string",
        "desiredRequestedUserClaims": [
            "string"
        ]
    }

Response:
::

    HTTP/1.1 201 Created
    Content-Type: application/json

    {
        "apiName": "string",
        "apiDisplayName": "string"
    }
	
.. note:: a 409 Conflict will be returned if an api with the same name already exist