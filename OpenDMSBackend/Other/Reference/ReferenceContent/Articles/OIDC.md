# OIDC-login

Additionally to the local login, OpenDMS offers a login via OpenID Connect (for example with Keycloak).
The backend exchanges the authorization-code itself (authorization-code-flow with PKCE), so the identity-provider-client should be a confidential client which authenticates with a client-secret.

## Configuration of the identity-provider

Example for Keycloak:

- Create a client of the type "OpenID Connect" in the desired realm.
- Turn on "Client authentication" (confidential client) and "Standard flow".
- Set "Valid redirect URIs" to the callback-page of the frontend, for example `https://opendms.example.com/oidc-callback`.
- Copy the client-secret from the "Credentials"-tab of the client.

The scopes `openid profile email` are requested. The claims `sub`, `preferred_username` and `email` are used.

## Configuration of OpenDMS

The providers are configured in the list `OIDCProviders` of the application-specific configuration in the configuration-file which the backend generates on its first start (see [the installation-article](./Installation.md)).
One entry per provider has the following properties:

| Property     | Meaning                                                                                              | Example                                                      |
| ------------ | ---------------------------------------------------------------------------------------------------- | ------------------------------------------------------------ |
| Id           | Unique id of the provider within OpenDMS. It is part of the user-names of the users of this provider. | `keycloak`                                                   |
| DisplayName  | Label of the provider in the login-form.                                                             | `Keycloak`                                                   |
| Authority    | Issuer-url of the provider. Must be an https-url.                                                    | `https://identitymanagement.example.com/realms/example`      |
| ClientId     | Client-id of the client in the provider.                                                             | `opendms`                                                    |
| ClientSecret | Client-secret of the confidential client.                                                            | (value from the "Credentials"-tab)                           |
| RedirectUri  | Callback-page of the frontend. Must be identical to the redirect-uri configured in the provider.     | `https://opendms.example.com/oidc-callback`                  |

The configuration-file contains the client-secret, so it must not be readable for others.

On the first login of an external account, OpenDMS creates a user named `<preferred_username>@<Id>` with the role for regular users.
The user-name of that user has to meet the same rules as the user-name of a registered user: it has to begin and to end with a printable character, and it must not be taken already. Otherwise the login is refused and no user is created.
