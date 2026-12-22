## Why

A client which is not the web-ui (a script which uploads scanned documents, an app) can only use OpenDMS with the
username and the password of a user. Such a client then holds the credentials of the account and can do everything the
user can do.
A user needs a credential which is made for a client, which is restricted to what the client needs and which can be
revoked without changing the password.

## What Changes

- A user generates access-tokens on the settings-page. A token has an id, an optional name and an optional
  expiration-moment. Only the hash of its value is stored (new table `UserAccessTokens`, `Migration000008`).
- A request with the value of a token in the header `X-AccessToken` is authenticated as the user of the token
  (`OpenDMSAuthenticationMiddleware`, `OpenDMSAuthorizationMiddleware`), except for the `UserController`.
- A token has two permissions, both switches: `IsAllowedToModify` and `IsAllowedToRetrieveSensitiveData`. Further
  switches are expected later. They are chosen by checkboxes when the token is generated, shown in the table of the
  tokens and not changeable afterwards.
- Every action declares by attributes of GRYLibrary whether it only reads (`ReadOnlyOperation`) and whether it returns
  sensitive data (`RetrievesSensitiveData`). A request which exceeds the permissions of its token is answered with 403.

## Capabilities

### New Capabilities

- `business-logic-access-tokens`: access-tokens which users generate, including their permissions.

## Impact

- Backend: new middlewares, `UserAccessToken`, DTOs, persistence, `BusinessLogicService`, `UserController`, attributes
  at the actions of `OpenDMSBackendController` and `ProfilePictureController`.
- Database: `Migration000008` for PostgreSQL and MariaDB.
- Frontend: new `access-tokens`-component on the settings-page, generated api-client, visual-regression-baselines of
  the settings-page.
- Requires GRYLibrary v2.1.18.
