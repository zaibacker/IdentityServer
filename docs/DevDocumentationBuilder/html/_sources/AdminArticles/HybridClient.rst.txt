*************
Hybrid Client
*************

Create an Hybrid Client
-----------------------

In order to create a new Hybrid Client you will need to provide some informations:

	- ClientId : This will be the id you will use to set up the authorization / openId connect (refer to client configuration)
	- ClientName : This will be the name displayed for this client on the info page
	- Client Urls : you will need to provide all the Url of the project that will use this client (otherwise you will get unAuthorize error)
	- Api List : Select all the apis you will to give this client access


The page should look like this:

.. image:: static/hybrid_client_create.png

Gather necessary informations to configure the client
-----------------------------------------------------

After that you will get the info you need to configure your client (refer to client configuration).

.. Caution:: Do not lose the Secret password otherwise you will have to regenerate it.

The page should look like this:

.. image:: static/hybrid_client_infos.png


.. Note:: In our projects all the Ticketing system projects are using it, can refer to those projects for live example