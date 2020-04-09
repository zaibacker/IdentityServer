********************************
Asp.Net MVC Client Configuration
********************************

Install IdentityServer NuGet
-----------------------------

.. figure:: static/IdentityModel_nugget.png
    :align: right
    :figwidth: 200px
	
First you will need to search and install those NuGet:

.. code:: C#

	IdentityModel;	
	Microsoft.AspNetCore.Authentication.JwtBearer (AspNetCore 3.x only);	
	Microsoft.AspNetCore.Authentication.OpenIdConnect (AspNetCore 3.x only);
	

Configuring IdentityServer for your AspNet CORE C# Client
---------------------------------------------------------

Now you will need to include some code in your Startup.cs

in the ConfigureServices method add this code:

.. code:: C#

	JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
	
	services.AddAuthentication(options =>
	{
		options.DefaultScheme = "DesiredCookiesName";
		options.DefaultChallengeScheme = "oidc";
	})
	.AddCookie("DesiredCookiesName", options =>
	{
		options.Cookie.Name = "DesiredCookiesName";
		options.Cookie.SameSite = SameSiteMode.None;
		options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
		// This page will be displayed in case an unauthorized exception happen
		options.AccessDeniedPath = Configuration["YourAccessDeniedPageUrl"];
	})
	.AddOpenIdConnect("oidc", options =>
	{
		options.SignInScheme = "DesiredCookiesName";
		
		 // The IdentityServer Endpoint provided by your IdentityServer Administrator
		options.Authority = Configuration["YourIdentityServerUrl"];
		options.RequireHttpsMetadata = false;

		//Basic client infos as they are registered into the IdentityServer Api
		options.ClientId = Configuration["YourClientId"];
		options.ClientSecret = Configuration["YourClientSecret"];

		options.ResponseType = "code id_token";

		options.SaveTokens = true;
		options.GetClaimsFromUserInfoEndpoint = true;
        
		//Add scopes to your client (all the apis you want to access)
		options.Scope.Add("Api1");
		options.Scope.Add("Api2");
		options.Scope.Add("Api3");

		//Add a Specific claims for the role based authentication 
		options.ClaimActions.MapJsonKey("role", "role", "role");
		options.TokenValidationParameters.RoleClaimType = "role";
		
		options.Events.OnRedirectToIdentityProvider = context =>
			{
				//Only useful if you have multiple cultures
				context.ProtocolMessage.UiLocales = Thread.CurrentThread.CurrentCulture.Name;
				return Task.CompletedTask;
			};
	});

.. note::
	if you do not want the SSO feature add this in your AddOpenIdConnect method:

	.. code:: C#

			options.Events.OnRedirectToIdentityProvider = context =>
			{
				//Only useful if you have multiple cultures
				context.ProtocolMessage.UiLocales = Thread.CurrentThread.CurrentCulture.Name;
				
				context.ProtocolMessage.Prompt = "login";
				
				return Task.CompletedTask;
			};

Then in your **Configure** method add this piece of code:

.. code:: C#

	app.UseAuthentication();
	//This should always be AFTER app.UseRouting() and app.UseCors() and BEFORE app.UseEndpoints
	app.UseAuthorization();

Now your Client is able to call IdentityServer to enable the users to LogIn/LogOut and retrieve the user informations from IdentityServer and also able to get a specific Bearer Token provided by IdentityServer in order to being able to call the Apis registered in the Scopes.

To trigger the login Redirection your need to add the **Authorize** decoration on the controller/method you wanna protect:

.. code:: C#

	[Authorize]

After login, you can request for a Bearer Token, this Token is need to communicate with any Apis protected by our IdentityServer:

.. code:: C#
	        
	await HttpContext.GetTokenAsync("access_token");

.. note::
    If you are not logged in, the Bearer Token will be null, so please be careful with this.
	

To trigger the logout process include this method in your project and call it on logout:
	 
.. code:: C#
    
	public void Logout()
	{
		return SignOut("DesiredCookiesName", "oidc");
	}
	
How to call an API using your bearer Token
------------------------------------------

Once you got a Bearer Token, you will be able to call the Apis registered under our IdentityServer.

To do so, you will need to add it in your HttpClient Request Headers like showed bellow:
	 
.. code:: C#
    
	client.DefaultRequestHeaders.Add("Authorization", "Bearer " + bearerToken);
	
.. Attention:: Don't forget to add "Bearer " in front of your token.

.. Attention:: The Api will return UnAuthorized (401) if you do not have access to the scope.


Send custom parameter to identity server on redirection 
-------------------------------------------------------

Sometimes you want to send some custom parameters to your login page.

To do so when you configure your AddOpenIdConnect on the client side in the OnRedirectToIdentityProvider add this:
	 
.. code:: C#

    context.ProtocolMessage.Parameters.Add(<your parameter name>, <your parameter value>);

.. note::
	the full piece of code should look like this:

	.. code:: C#

			options.Events.OnRedirectToIdentityProvider = context =>
			{
				//Only useful if you have multiple cultures
				context.ProtocolMessage.UiLocales = Thread.CurrentThread.CurrentCulture.Name;
				
				context.ProtocolMessage.Parameters.Add(<your parameter name>, <your parameter value>);
				
				return Task.CompletedTask;
			};

.. note::
    This will be call every time you redirect or ask for a token, at this point you have access to your HttpContext too. You can get it by using context.HttpContext, at this point your context will be the same as everywhere else so you can fetch any value you want.
	
Now on your identity server side you will need to modify the login endpoint code to get this value.

.. code:: C#
    
	var context = await _interaction.GetAuthorizationContextAsync(returnUrl);
	
	var parameterValue = context?.Parameters[<your parameter name>]


.. warning:: If you do not have access to the identity server code ask the person in change to do the change you need.

How to refresh your bearer token
--------------------------------

Sometimes you will want to refresh your bearer token and replace the old one by the new one

Here is an example of how to do that:
	 
.. code:: C#
    
	public async Task<bool> RefreshUserToken()
        {
            using var client = new HttpClient();
            
			var disco = await client.GetDiscoveryDocumentAsync(new DiscoveryDocumentRequest
            {
                Address = <<your identity server url>>
            });

            if (disco.IsError)
                return false;

            var refreshToken = await HttpContext.GetTokenAsync("refresh_token");

            var tokenResult = await client.RequestRefreshTokenAsync(new RefreshTokenRequest
            {
                Address = disco.TokenEndpoint,

                ClientId = <<your client id>>,
                ClientSecret = <<your client secret>>,
                RefreshToken = refreshToken
            });

            if (!tokenResult.IsError)
            {
                var oldIDToken = await HttpContext.GetTokenAsync("id_token");

                var tokens = new List<AuthenticationToken>
                {
                    new AuthenticationToken
                    {
                        Name = OpenIdConnectParameterNames.IdToken,
                        Value = oldIDToken
                    },
                    new AuthenticationToken
                    {
                        Name = OpenIdConnectParameterNames.AccessToken,
                        Value = tokenResult.AccessToken
                    },
                    new AuthenticationToken
                    {
                        Name = OpenIdConnectParameterNames.RefreshToken,
                        Value = tokenResult.RefreshToken
                    },
                    new AuthenticationToken
                    {
                        Name = "expires_at",
                        Value = (DateTime.UtcNow + TimeSpan.FromSeconds(tokenResult.ExpiresIn))
                            .ToString("o", CultureInfo.InvariantCulture)
                    }
                };
                
                var info = await HttpContext.AuthenticateAsync(<<the cookie name your defined in your startup>>); //.AddCookie("DesiredCookiesName", options =>
                    
                info.Properties.StoreTokens(tokens);

                await HttpContext.SignInAsync(<<the cookie name your defined in your startup>>, info.Principal, info.Properties);

                return true;
            }

            return false;
        }
	
.. warning:: this will replace your old token by the new one and you wont have to worry about anything after

.. note:: This can be useful if you changed your user role for example in the case of a service upgrade subscription you will get a token with the new service/role added

Extra Feature
-------------

You can also restrict part of your client for users with certain Roles like Admin for example.

.. code:: C#

	[Authorize(Roles = "Role1, Role2")]
	
Usage Example
-------------

Forcing people to Login before accessing your controller:

.. code:: C#

	[Authorize]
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
    In this case any method inside your controller can not be accessed before the user successfully logged in on IdentityServer.
	

It's also possible to protect only one method with this process by adding Authorize only on the targeted method:

.. code:: C#

	public class YourController
	{
		public method1()
		{xxxxxx}
		
		[Authorize]
		public method2()
		{xxxxxx}
	}
	
.. note::
    In this case only method2 will require the user to successfully login on IdentityServer before accessing it.
	
	
Reading the user Informations from the Bearer Token:

.. code:: C#

	User.Claims.FirstOrDefault(x => x.Type == JwtClaimTypes.Email)?.Value;
	Request.HttpContext.User.Claims.FirstOrDefault(c => c.Type == JwtClaimTypes.Email)?.Value;
	
.. note::
    Here in both case we are able to get the User email if the user provided it during the registration, otherwise this value will be empty