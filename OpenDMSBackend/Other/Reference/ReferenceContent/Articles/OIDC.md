# OIDC-login

Additionally to the local login, OpenDMS offers a login via OpenID Connect (for example with Keycloak).
The backend exchanges the authorization-code itself (authorization-code-flow with PKCE), so the identity-provider-client should be a confidential client which authenticates with a client-secret.

## Configuration of the identity-provider

Example for Keycloak:

- Create a client of the type "OpenID Connect" in the desired realm.
- Turn on "Client authentication" (confidential client) and "Standard flow".
- Set "Valid redirect URIs" to the callback-page of the frontend, for example `https://opendms.example.com/oidc-callback`.
- Copy the client-secret from the "Credentials"-tab of the client.

The scopes `openid profile email` are requested. The claims `sub`, `preferred_username`, `email`, `given_name` and `family_name` are used.

## Configuration of OpenDMS

The providers are configured in the list `OIDCProviders` of the application-specific configuration in the configuration-file which the backend generates on its first start (see [the installation-article](./Installation.md)).
One entry per provider has the following properties:

| Property     | Meaning                                                                                              | Example                                                      |
| ------------ | ---------------------------------------------------------------------------------------------------- | ------------------------------------------------------------ |
| Id           | Unique id of the provider within OpenDMS. The users of this provider are assigned to it by this id.   | `keycloak`                                                   |
| DisplayName  | Label of the provider in the login-form.                                                             | `Keycloak`                                                   |
| Authority    | Issuer-url of the provider. Must be an https-url.                                                    | `https://identitymanagement.example.com/realms/example`      |
| ClientId     | Client-id of the client in the provider.                                                             | `opendms`                                                    |
| ClientSecret | Client-secret of the confidential client.                                                            | (value from the "Credentials"-tab)                           |
| RedirectUri  | Callback-page of the frontend. Must be identical to the redirect-uri configured in the provider.     | `https://opendms.example.com/oidc-callback`                  |

The configuration-file contains the client-secret, so it must not be readable for others.

On the first login of an external account, OpenDMS creates a user with the role for regular users, whose name is the value of the claim `preferred_username` (when the identity-provider does not deliver that claim, the value of the claim `email` is taken instead, and without that one the value of the claim `sub`).
The user is recognized by the id of the provider and the claim `sub` afterwards, so its name in OpenDMS does not change when the name is changed in the identity-provider.
The id of the provider must not be changed after its first user logged in, because the existing users would not be recognized anymore.
A user who was created by a former version keeps its name `<preferred_username>@<Id>`.
The user-name of that user has to meet the same rules as the user-name of a registered user: it has to begin and to end with a printable character, and it must not be taken already (neither by a local user nor by a user of another provider). Otherwise the login is refused and no user is created.

## Display-name

The web-application shows a user with its display-name.
On every login of an external account, OpenDMS takes over the claims `given_name` and `family_name` (a name without a printable character is treated as not given).
When at least one of them is given, the display-name is `<given_name> <family_name> (<user-name>)`, for example `Jane Doe (jdoe)`, `Jane (jdoe)` or `Doe (jdoe)`.
Otherwise, and for every local user, the display-name is the user-name.
