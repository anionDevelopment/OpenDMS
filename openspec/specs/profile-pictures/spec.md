# profile-pictures Specification

## Purpose

Defines where the profile-picture of a user comes from, who is allowed to contact the profile-picture-provider and
what is shown when no picture is available.

## Requirements

### Requirement: An administrator enables the profile-pictures from Gravatar

An administrator SHALL be able to enable and to disable with a checkbox on the dashboard of the admin-area that the
profile-pictures of all users are taken from Gravatar when available. The decision SHALL be stored in the table of
the installation-wide settings. It SHALL be disabled until an administrator enables it.

#### Scenario: The retrieval is disabled

- **WHEN** the retrieval from Gravatar is disabled
- **THEN** the backend does not contact Gravatar and delivers no profile-picture

#### Scenario: A user who is not an administrator tries to change the setting

- **WHEN** a user who is not an administrator tries to enable or disable the retrieval
- **THEN** the request is refused and the setting stays unchanged

### Requirement: Only the backend contacts Gravatar

Only the backend SHALL retrieve pictures from Gravatar. A client SHALL never request anything from Gravatar and SHALL
get a profile-picture only from the backend.

#### Scenario: A client shows a profile-picture

- **WHEN** a client shows the profile-picture of a user, no matter whether it is the logged-in user or another one
- **THEN** it requests the picture from the backend and from nowhere else

### Requirement: A profile-picture is delivered out of the database

The backend SHALL store a retrieved picture in the database and SHALL deliver a profile-picture out of the database
in every case. It SHALL retrieve the picture from Gravatar when it is requested and none is stored yet, and SHALL
retrieve it again when the stored one is older than one day, so that a changed picture is updated.

#### Scenario: No picture is stored yet

- **WHEN** the picture of a user is requested for the first time
- **THEN** the backend retrieves it from Gravatar, stores it and delivers the stored picture

#### Scenario: A current picture is stored

- **WHEN** the picture of a user is requested and the stored one is not older than one day
- **THEN** the backend delivers the stored picture without contacting Gravatar

#### Scenario: The stored picture is outdated

- **WHEN** the picture of a user is requested and the stored one is older than one day
- **THEN** the backend retrieves it again, replaces the stored picture and delivers it

#### Scenario: Gravatar can not be reached

- **WHEN** the picture has to be retrieved and Gravatar can not be reached
- **THEN** the backend delivers what is stored already and tries again with the next request

### Requirement: The pictogram is shown when no picture is available

The user-interface SHALL show the pictogram of a user wherever no profile-picture is available: when the retrieval
is disabled, when the user has no email-address or when Gravatar has no picture for the user.

#### Scenario: Gravatar has no picture for a user

- **WHEN** Gravatar has no picture for the email-address of a user
- **THEN** the backend remembers that for one day and the user-interface shows the pictogram
