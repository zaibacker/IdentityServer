***********************************
OpenId Connect Related Informations
***********************************

Accessing the Well know page
----------------------------

To access the well known page from your browser you will need to input **/.well-known/openid-configuration** after your IdentityServer endpoint.

To access the well known page from your code you will need to do this:

.. code:: bash

	var discoveryResponse = await YourHttpClient.GetDiscoveryDocumentAsync(new DiscoveryDocumentRequest { Address = "Your IdentityServer Endpoint" });

Then you can call all the different endpoint related to openId Connect

.. Attention:: This required to have the IdentityModel nugget installed.

.. note:: 
	 Full documentation about OpenId Connect Discovery Endpoint https://openid.net/specs/openid-connect-discovery-1_0.html
	