****************************
Angular Client Configuration
****************************

Install OpenId connect library
------------------------------
	
First, you will need to install the OpenId connect library in your project:

.. code:: bash

	npm install oidc-client --save

Configuring IdentityServer for your Angular Client
---------------------------------------------------------

Now let create an authentication service in your project.

in your src/app folder an an auth.service.ts file, then put the code bellow inside.

in the ConfigureServices method add this code:

.. code:: typescript

	import { Injectable } from '@angular/core';
	import { UserManager, UserManagerSettings, User } from 'oidc-client';

	@Injectable({
	  providedIn: 'root'
	})	
	export class AuthService {

	  private manager = new UserManager(getClientSettings());
	  private user: User = null;

	  constructor() {
		this.manager.getUser().then(user => {
		  this.user = user;
		});
	  }

	  isLoggedIn(): boolean {
		return this.user != null && !this.user.expired;
	  }

	  //get all user infos
	  getUserProfile(): any {
		if (this.isLoggedIn())
		  return this.user.profile;

		return null;
	  }

	  getAuthorizationHeaderValue(): string {
		return `${this.user.token_type} ${this.user.access_token}`;
	  }

	  startAuthentication(): Promise<void> {
		return this.manager.signinRedirect();
	  }

	  startsignout(): Promise<void> {
		return this.manager.signoutRedirect();
	  }

	  async completeAuthentication(): Promise<boolean> {
		await this.manager.signinRedirectCallback()
		  .then(user => {
			this.user = user;
		  });
		return true;
	  }
	}
	export function getClientSettings(): UserManagerSettings {
	  return {
		authority: "Identity Server endpoint",
		client_id: "your client ID",
		redirect_uri: "your redirection URI",
		post_logout_redirect_uri: "your post logout redirection URI",
		response_type: "code",
		scope: "your scopes",
		filterProtocolClaims: true,
		loadUserInfo: true
	  };
	}
	

.. important::
	All the info into your UserManagerSettings need to be registered into Identity Server
	
Now we will create an Authentication guard service, this service will check if the user is already login and if he isn't will trigger the login process automatically.

.. code:: typescript

	import { Injectable } from '@angular/core';
	import { CanActivate } from '@angular/router';
	import { AuthService } from './auth.service';

	@Injectable({
	  providedIn: 'root'
	})
	export class AuthGuardService implements CanActivate {
	  
	  constructor(private authService: AuthService) { }

	  canActivate(): boolean {
		if (this.authService.isLoggedIn()) {
		  return true;
		}

		this.authService.startAuthentication();
		return false;
	  }
	}

The last step is to create an auth-callback component, to do so let's create and auth-callback folder and inside put a auth-callback.component.html and auth-callback.component.ts.

For this demo we will do things simple, you can later customize your callback to do what you want it to do.
	
auth-callback.component.html:

.. code:: html

	<p>
	  Redirecting to my page ..
	</p>


auth-callback.component.ts :

.. code:: C#

	import { Component, OnInit } from '@angular/core';
	import { Router } from '@angular/router';
	import { AuthService } from '../auth.service';

	@Component({
	  selector: 'app-auth-callback',
	  templateUrl: './auth-callback.component.html',
	  styles: []
	})
	export class AuthCallbackComponent implements OnInit {
	  authenticated: boolean = false;
	  
	  constructor(private authService: AuthService, private router: Router) 
	  { }

	  async ngOnInit() {
		this.authenticated = await this.authService.completeAuthentication(); 
		if (this.authenticated) {
			this.router.navigate(['/home']);
		}
	  }
	}
	
.. note::
	This callback component is where you should be redirected to after successfully login into Identity Server
	
.. Attention::
	In this situation your redirect_uri should be something like this https://Your_url/auth-callback in your auth.service configuration and registered in Identity Server.
	
Now we will register our components in the app.module.ts file.

.. code:: C#

	import { AuthService } from './auth.service';
	import { AuthGuardService } from './auth-guard.service';
	import { AuthCallbackComponent } from './auth-callback/auth-callback.component';
	
	@NgModule({
		declarations: [
			xxxxxx,
			AuthCallbackComponent,
			xxxxxx
		],
		providers: [AuthGuardService, AuthService],
		imports: [
			xxxxxxxx,
			RouterModule.forRoot([
				xxxxxxx
				{ path: 'auth-callback', component: AuthCallbackComponent },
				xxxxxxx
			])
		]
		
		
Now let's implement our login Button, you can create it where you want to, add the code bellow into your typescript and call it from your html:

.. code:: C#
	        
	async login() {
		await this.authService.startAuthentication();
	  }
	  
.. important::
    Don't forgot to import your AuthService in your typescript
	
.. note::
	This will trigger the redirection to our Identity Server login page, after login in the user will be redirected to our auth-callback page


To trigger the logout process, add the code bellow into your typescript and call it from your html:
	 
.. code:: typescript
    
	async logout() {
		await this.authService.startsignout();
	  }
	
.. note::
	This will trigger the redirection to our Identity Server logout page, after logout the user will be redirected to your post_logout_redirect_uri

	
How get user infos after login
------------------------------

Once you successfully logged in, you can access your user infos and get a bearer token from our auth.service.

to access your user infos, you need to call the getUserProfile() from our auth.service and the you can read all the info inside.

Here is an example of how to get your user profile and get is name:

.. code:: typescript
    
	getName() {
		 if (this.authService.isLoggedIn()) {
			this.name = this.authService.getUserProfile().name;
		  }
	  }

	  
Here is an example of how to get your user Bearer Token:

.. code:: typescript
    
	getBearerToken() {
		 if (this.authService.isLoggedIn()) {
			this.token = this.authService.getAuthorizationHeaderValue();
		  }
	  }

.. note::
	this token is necessary to call any scope(api) registered behind our Identity Server and should be added in all your request to those apis in the header under the key "Authorization"
	

.. Attention:: The Api will return UnAuthorized (401) if you do not have access to the scope your tried to call.


Extra Infos
-----------

Here are some of the info you can get from your user profile if he provided them, otherwise those value will be empty:

.. code:: C#

	sub
	name
	role
	email
	email_verified
	phone_number
	preferred_username
	address
	birthdate
	gender
	
.. note::
    This is not an exhaustive list, more might be added in the future.
	
To force a user to login before accessing a specific component you will need to add this in your appmodule.ts:

.. code:: typescript
    
	RouterModule.forRoot([
		  { path: 'xxxxxx', component: YourComponent, canActivate: [AuthGuardService] }
		])
		
.. note::
	this will start the login process same as if the user clicked on login but automatically, note that this component wont be accessible at all if the user isn't logged in