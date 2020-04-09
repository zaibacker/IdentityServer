
Update User Infos endpoint
==========================

The Update User Infos endpoint can be used to update various number of user infos.

.. note:: the change will happen to the account liked to the userId contained in your access_token

Parameters:

``newFirstName``
    New user Given Name (Optional)
	
``newLastName``
    New user Family Name(Optional)
	
``newKanaFirstName``
    New user Kana Given Name (Optional)
	
``newKanaLastName``
    New user Kana Family Name(Optional)
	
``newPrefecture``
    New user Prefecture(Optional)
	
``newCity``
    New user City (Optional)
	
``newPhoneNumber``
    New user Phone Number (Optional)
	
``newGender``
    New user Gender (Optional)
	
``newBirthDate``
    New user Birth Day(Optional)
	
``Authorization``
    your access token (Required)

.. warning:: even if all the field are Optional passing at least one of them is required

Possible return code:
	- ``204 NoContent``
	- ``422 UnprocessableEntity``

Example
^^^^^^^

Request:
::

    PATCH /api/v1/User/UpdateUser

    Authorization: Bearer <access_token>
	
    {
        "newFirstName": "string",
        "newLastName": "string",
        "newKanaFirstName": "string",
        "newKanaLastName": "string",
        "newPrefecture": "string",
        "newCity": "string",
        "newPhoneNumber": "string",
        "newGender": "string",
        "newBirthDate": "2020-02-19T05:12:47.766Z"
    }

Response:
::

    HTTP/1.1 204 Success


.. warning:: a 422 Unprocessable Entity will be returned if no new parameters are provided, at least 1 one the optional fields should be provided