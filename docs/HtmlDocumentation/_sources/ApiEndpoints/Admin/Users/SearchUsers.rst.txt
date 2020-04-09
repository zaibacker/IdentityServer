
Search User endpoint
====================

The Search User endpoint can be used to get a list of all users filtered by search value.
This endpoint will return a paginated object.

Parameters:

``SearchValue``
    The values you wanna search one (Required)

.. caution:: the id server is currently filtering on email, userName, given and family name, phone numbers and roles

``Authorization``
    your access token (Required)

Possible return code:
	- ``200 Ok``
	- ``422 UnprocessableEntity``

Example
^^^^^^^

Request:
::

    POST /api/v1/Admin/Users/Search?pageNumber=1

    Authorization: Bearer <access_token>

    [
        "string"
    ]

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
	
.. warning:: a 422 Unprocessable Entity will be returned if no search value are given