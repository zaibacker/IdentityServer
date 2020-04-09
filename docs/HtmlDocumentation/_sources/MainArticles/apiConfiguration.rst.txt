*****************************
ASPNET CORE Api Configuration
*****************************

NuGet Install
-------------

.. figure:: static/IdentityServer_access_token_validator.png
    :align: right
    :figwidth: 200px
	
	
First you will need to search and install this NuGet:

.. code:: bash

	IdentityServer4.AccessTokenValidation  (please install the NuGet matching your project version of AspNet.Core)	
	Microsoft.AspNetCore.Authentication.JwtBearer (AspNetCore 3.x only);	
	Microsoft.AspNetCore.Authentication.OpenIdConnect (AspNetCore 3.x only);
	
Configuring IdentityServer for your Api
---------------------------------------

Now you will need to include some code in your Startup.cs.

in the ConfigureServices method add this code:

.. code:: C#

	services.AddAuthentication("Bearer")
	 .AddIdentityServerAuthentication(options =>
	 {
		 // The IdentityServer Endpoint provided by your IdentityServer Administrator
		 options.Authority = Configuration["YourIdentityServerUrl"];
		 options.RequireHttpsMetadata = true;	 
		 // The Api name your Administrator registered
		 options.ApiName = Configuration["YourApiName"];
		 options.RoleClaimType = JwtClaimTypes.Role;
		 options.SaveToken = true;
	 });
	 
.. note::
    This can also be implemented with a basic  services.AddAuthentication("Bearer").AddJwtBearer(xxxx) if you do not want to use the IdentityServer4.AccessTokenValidation NuGet but only the basic Microsoft.AspNetCore.Authentication.JwtBearer NuGet
	
Now your Api is protected By identity server, to trigger the authorization you need to add on top of the methods/controllers you want to protect
this line of code:

.. code:: C#

	[Authorize(AuthenticationSchemes = "Bearer")]
	
A Role Base authentication is also possible by adding the role in the Authorize decoration

.. code:: C#

	[Authorize(AuthenticationSchemes = "Bearer", Roles = "role1, role2"))]
	
.. note::
    The roles are created and manage by your IS administrator, please refer to him about the available roles.
	

Accessing User Infos from the Bearer Token
------------------------------------------

When someone call you with a Bearer Token, you will have the possibility to retrieve some of the user Informations.

To do so, You need to read the infos in the User object
(**full type: ClaimsPrincipal ControllerBase.User**).

You can also get them from the Request directly in case you are not in a controller like this **Request.HttpContext.User.Claims**


Usage Example
-------------

Protecting your Api Controller with the Authorize decoration:

.. code:: C#

	[Authorize(AuthenticationSchemes = "Bearer")]
	public class YourController
	{
		public method1()
		{xxxxxx}
		public method2()
		{xxxxxx}	
		public method3()
		{xxxxxx}
	}
	
.. note::
    In this case any method inside your controller can not be called by a client not registered in our IdentityServer and a Bearer Token is needed in order to communicate with you.
	
	
Reading the user Informations from the Bearer Token:

.. code:: C#

	User.Claims.FirstOrDefault(x => x.Type == JwtClaimTypes.Email)?.Value;	
	Request.HttpContext.User.Claims.FirstOrDefault(c => c.Type == JwtClaimTypes.Email)?.Value;
	
.. note::
    Here in both case we are able to get the User email if the user provided it during the registration, otherwise this value will be empty
		
.. note::
    It is also possible to retrieve the Bearer sent to you by using Request.Headers["Authorization"];
