## ADDED Requirements

### Requirement: A user generates access-tokens on the settings-page

A user SHALL be able to generate an access-token on the settings-page of the web-ui. A token SHALL have an id, an
optional name and an optional expiration-moment. Its value SHALL be generated with
`GRYLibrary.Core.Misc.Utilities.GenerateSecureRandomValue` with the prefix `opendms`, so that it has the form
`opendms_<64 random hex-characters>`.

#### Scenario: A token is generated

- **WHEN** a user generates a token
- **THEN** its value is shown once on the settings-page and is not retrievable afterwards
- **AND** its id is shown together with its value, so that the user can assign the value to the token in the list of
  tokens

#### Scenario: A token is generated with an expiration-moment in the past

- **WHEN** a user generates a token with an expiration-moment which is not in the future
- **THEN** it is refused

### Requirement: Only the hash of the value of a token is stored

The database SHALL store only the hex-encoded sha256-hash of the value of a token (table `UserAccessTokens`), never
the value itself.

#### Scenario: The database is read

- **WHEN** somebody reads the table `UserAccessTokens`
- **THEN** no value of a token can be taken from it

### Requirement: A user sees and deletes the own tokens

The settings-page SHALL show a table of the tokens of the user with their name, their id, their
expiration-moment and their permissions and SHALL offer to delete each of them. It SHALL never show the value of an existing token.

#### Scenario: A token of another user is to be deleted

- **WHEN** a user tries to delete a token which belongs to another user
- **THEN** it is refused as if the token did not exist, and the token stays usable

#### Scenario: A token is deleted

- **WHEN** a user deletes a token
- **THEN** every request with its value is rejected from then on

### Requirement: A token replaces the login

A request which contains the value of a usable token in the header `X-AccessToken` SHALL be authenticated as the user
of the token and SHALL be authorized with the roles of that user, within the permissions of the token. This applies to the actions of every controller except
the `UserController`. The check is done by `OpenDMSAuthenticationMiddleware` and `OpenDMSAuthorizationMiddleware`, which
extend the middlewares of GRYLibrary.

#### Scenario: A client uses a token

- **WHEN** a client sends only the value of a token, without a username
- **THEN** it can do what the user of the token can do outside of the `UserController`, as far as the permissions of the
  token allow it

### Requirement: A token is not usable for the user-controller

The `UserController` SHALL NOT be accessible with the value of a token, so that a token can not log in, change the
account of the user (for example the password) or generate, list or delete tokens. For this, the `UserController` is
marked with `NotAccessibleWithUserAccessTokenAttribute`.

#### Scenario: A token is used for the user-controller

- **WHEN** a request to an action of the `UserController` contains the value of a token instead of the access-token of
  a login
- **THEN** the request is treated as not authenticated

### Requirement: An expired token is rejected but kept

A token whose expiration-moment is reached SHALL be rejected. It SHALL stay in the table of the settings-page until the
user deletes it.

#### Scenario: An expired token is used

- **WHEN** a request contains the value of an expired token
- **THEN** the request is treated as not authenticated

### Requirement: A token is restricted by its permissions

A token SHALL have the permissions `IsAllowedToModify` and `IsAllowedToRetrieveSensitiveData`, which are stored per
token in the table `UserAccessTokens`. A request which is authenticated with a token SHALL only be permitted if the
token has every permission the called action requires. The access-token of a login SHALL NOT be restricted by this.

#### Scenario: A token without any permission reads data which is not sensitive

- **WHEN** a request to `GetFolder` contains a token without any permission
- **THEN** the request is answered like a request of the user of the token

### Requirement: An action modifies data unless it is marked as read-only

An action SHALL be treated as modifying data unless it is marked with `ReadOnlyOperation` (an attribute of GRYLibrary).
An action which modifies data SHALL require the permission `IsAllowedToModify`.

#### Scenario: A token without the permission to modify calls a modifying action

- **WHEN** a request to an action which is not marked with `ReadOnlyOperation` (for example `AddDocument`) contains a
  token with `IsAllowedToModify` = `false`
- **THEN** the request is answered with 403 and nothing is changed

### Requirement: An action returns sensitive data only if it is marked so

An action SHALL be treated as returning sensitive data only if it is marked with `RetrievesSensitiveData` (an attribute
of GRYLibrary). Such an action SHALL require the permission `IsAllowedToRetrieveSensitiveData`. The marked actions are
the ones which return the content, the preview or the summaries of documents: `GetDocument`,
`GetDocumentFromReadableId`, `GetDocumentPreview`, `GetLatestDocuments`, `GetVersionHistory` and `Search`.

#### Scenario: A token without the permission to retrieve sensitive data requests sensitive data

- **WHEN** a request to an action which is marked with `RetrievesSensitiveData` (for example `GetDocument`) contains a
  token with `IsAllowedToRetrieveSensitiveData` = `false`
- **THEN** the request is answered with 403

#### Scenario: A token without the permission to retrieve sensitive data requests names and structure

- **WHEN** a request for names, ids or the structure of storage-locations and folders, for tags or for
  metadata-field-definitions contains a token with `IsAllowedToRetrieveSensitiveData` = `false`
- **THEN** the request is not refused because of that permission, because this is not sensitive data

### Requirement: The permissions are chosen once

The settings-page SHALL offer one checkbox per permission when a token is generated, both not checked initially, and
SHALL show the permissions of every token in the table of the tokens. The permissions of a token SHALL NOT be
changeable after the token was generated.

#### Scenario: A token is generated without checking a checkbox

- **WHEN** a user generates a token and checks no checkbox
- **THEN** the token has neither permission

#### Scenario: The permissions of a token are to be changed

- **WHEN** a user wants other permissions for a client
- **THEN** the user has to generate a new token, because neither the web-ui nor the api offer to change them
