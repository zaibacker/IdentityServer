*************************
Authorization Code Client
*************************

Create an Authorization Code Client
-----------------------------------

In order to create a new Authorization Code Client you will need to provide some informations:

	- ClientId : This will be the id you will use to set up the authorization / openId connect (refer to client configuration)
	- ClientName : This will be the name displayed for this client on the info page
	- Client Redirect Urls : you will need to provide the exact redirection Url of the project that will use this client (otherwise you will get unAuthorize error)
	- Client Post Logout Redirect Urls : you will need to provide the exact post logout redirect Url of  the project that will use this client (otherwise you will get unAuthorize error)
	- Client Cors Urls : you will need to provide the base Url of  the project that will use this client (otherwise you will get unAuthorize error)
	- Api List : Select all the apis you will to give this client access


The page should look like this:

.. image:: static/authorization_code_client_create.png

Gather necessary informations to configure the client
-----------------------------------------------------

After that you will get the info you need to configure your client (refer to client configuration).

.. Note:: Secret is optional and not activated right now, if need need to update the identity server

The page should look like this:

.. image:: static/authorization_code_client_infos.png


.. Note:: In our projects STVV is using it, can refer to this project for live example