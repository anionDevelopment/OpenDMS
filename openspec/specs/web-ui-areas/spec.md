# web-ui-areas Specification

## Purpose

Defines that the web-ui is split into a separate admin-area and user-area.

## Requirements

### Requirement: Separated Admin-Area and User-Area

The web-ui SHALL provide an admin-area and a user-area as separate areas.

#### Scenario: Administrative functions

- **WHEN** a function is administrative
- **THEN** it is located in the admin-area

#### Scenario: Regular user-functions

- **WHEN** a function is a regular user-function
- **THEN** it is located in the user-area

### Requirement: Landing-page after the login

The web-ui SHALL show the dashboard of the user-area after a successful login, independent of the roles of the user.

#### Scenario: Login of an administrator

- **WHEN** an administrator logs in, with user-name and password or via an oidc-provider
- **THEN** the dashboard of the user-area (`/user/dashboard`) is shown

#### Scenario: Login of a regular user

- **WHEN** a user who is not an administrator logs in, with user-name and password or via an oidc-provider
- **THEN** the dashboard of the user-area (`/user/dashboard`) is shown

### Requirement: Link to the admin-area

The menu of the user-area SHALL offer the link to the admin-area only to an administrator. Whether the user is an administrator is taken from the user-information which the backend delivers for the logged-in user.

#### Scenario: Menu of an administrator

- **WHEN** an administrator opens a page of the user-area
- **THEN** the menu contains the entry which leads to the admin-area

#### Scenario: Menu of a regular user

- **WHEN** a user who is not an administrator opens a page of the user-area
- **THEN** the menu does not contain an entry which leads to the admin-area
