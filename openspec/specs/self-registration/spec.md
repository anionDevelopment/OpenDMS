# self-registration Specification

## Purpose

Defines who decides whether somebody without an account is allowed to register one, and where that decision is
stored.

## Requirements

### Requirement: An administrator enables or disables the self-registration

An administrator SHALL be able to enable and to disable the self-registration with a checkbox on the dashboard of
the admin-area. The decision SHALL be stored in the table of the installation-wide settings. Nobody else SHALL be
able to change it.

#### Scenario: The self-registration is disabled

- **WHEN** an administrator disabled the self-registration
- **THEN** a request to register a new account is refused

#### Scenario: No administrator decided yet

- **WHEN** no administrator changed the setting yet
- **THEN** the value `RegistrationIsEnabled` of the configuration-file applies

#### Scenario: A user who is not an administrator tries to change the setting

- **WHEN** a user who is not an administrator tries to enable or disable the self-registration
- **THEN** the request is refused and the setting stays unchanged
