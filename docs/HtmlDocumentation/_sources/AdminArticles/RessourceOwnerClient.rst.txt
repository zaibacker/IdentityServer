**********************
Resource Owner Client
**********************

Create an Resource Owner Client
-------------------------------

In order to create a new Resource Owner Client you will need to provide some informations:

	- ClientId : This will be the id you will use to set up the authorization / openId connect (refer to client configuration)
	- ClientName : This will be the name displayed for this client on the info page
	- Api List : Select all the apis you will to give this client access


The page should look like this:

.. image:: static/resource_owner_client_create.png

Gather necessary informations to configure the client
-----------------------------------------------------

After that you will get the info you need to configure your client (refer to client configuration).

.. Caution:: Do not lose the Secret password otherwise you will have to regenerate it.

The page should look like this:

.. image:: static/resource_owner_client_infos.png


.. Note:: In our projects STVV (Mobile app) is using it, can refer to this project for live example