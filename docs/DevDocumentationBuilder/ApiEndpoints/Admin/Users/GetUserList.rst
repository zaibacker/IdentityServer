
Get User List endpoint
======================

The User List endpoint can be used to get a list of all users registered in your id server.
This endpoint will return a paginated object.

Parameters:

``Authorization``
    your access token (Required)

Possible return code:
	- ``200 Ok``

Example
^^^^^^^

Request:
::

    GET /api/v1/Admin/Users/List?pageNumber=1

    Authorization: Bearer <access_token>

Response:
::

    HTTP/1.1 200 OK
    Content-Type: application/json

    {
        "currentPage": 0,
        "totalPages": 0,
        "pageSize": 0,
        "totalCount": 0,
        "firstPage": "string",
        "lastPage": "string",
        "previousPage": "string",
        "nextPage": "string",
        "users": [
            {
                "id": "string",
                "userName": "string",
                "givenName": "string",
                "familyName": "string",
                "phone": "string",
                "email": "string",
                "userRoles": [
                    "string"
                ],
                "registrationDate": "2020-02-18T05:10:38.061Z"
            }
        ],
        "hasPrevious": true,
        "hasNext": true
    }