# user-settings Specification

## Purpose

Defines which settings a user can choose for themselves, how they are stored and how they take effect in the
user-interface.

## Requirements

### Requirement: Every setting of a user has a table of its own

Every setting of a user SHALL be stored in a table of its own whose name begins with `UserSettings`
(`UserSettingsTheme`, `UserSettingsTimeFormat`, `UserSettingsCulture`, `UserSettingsDefaultContainer`). A user SHALL have at most
one entry per table, and a table whose setting has a fixed set of values SHALL only accept these values.

#### Scenario: A value which is not part of the set is stored

- **WHEN** a color-scheme other than `system`, `light` and `dark`, or a time-format other than `Iso8601`, `American`
  and `European` is to be stored
- **THEN** it is refused and the stored value stays unchanged

#### Scenario: A value which is not a culture-identifier is stored

- **WHEN** a culture which is not a culture-identifier like `en` or `de-AT` is to be stored
- **THEN** it is refused and the stored value stays unchanged

#### Scenario: A user did not choose a value

- **WHEN** a user has no entry for a setting
- **THEN** the backend reports that setting as not set, and the user-interface uses the default of the setting: the
  color-scheme `system`, the time-format `Iso8601`, the culture `en`, no default-container

### Requirement: Every setting of a user is optional and can be unset

Every setting of a user SHALL be optional. The settings-page SHALL show a setting which the user did not choose as
not set, together with the default which applies instead. A setting which the user chose SHALL offer a discreet
`unset`-button right of its control which removes the choice again.

The api-endpoint which stores a setting SHALL be the one which removes it: a setting which is sent without a value
(`null`) SHALL be deleted from the database, so that the user has no entry for it anymore.

#### Scenario: A setting is not set

- **WHEN** a user who did not choose a value for a setting opens the settings-page
- **THEN** the control of that setting shows no chosen value, a text next to it names the default which applies, and
  no `unset`-button is shown for it

#### Scenario: A setting is set

- **WHEN** a user who chose a value for a setting opens the settings-page
- **THEN** the control of that setting shows the chosen value and an `unset`-button is shown right of it

#### Scenario: A setting is unset

- **WHEN** a user uses the `unset`-button of a setting
- **THEN** the setting is sent without a value to the api-endpoint which stores it, the entry of the user for that
  setting is deleted and the settings-page shows the setting as not set again

#### Scenario: A setting which is not set is unset

- **WHEN** a setting for which the user has no entry is sent without a value
- **THEN** the request succeeds and the user still has no entry for it

### Requirement: A user chooses the color-scheme

A user SHALL be able to choose the color-scheme (`system`, `light` or `dark`) on the settings-page. The choice SHALL
be stored for the user, so that it applies again after a new login and on another device.

#### Scenario: The color-scheme is changed

- **WHEN** a user changes the color-scheme on the settings-page
- **THEN** the user-interface follows it immediately and the stored value of the user is updated

### Requirement: A user chooses the format of timestamps

A user SHALL be able to choose on the settings-page in which format timestamps are shown. Every format SHALL show
the offset of the time-zone, and a timestamp SHALL be shown in the time-zone of the device.

| Format   | Example                      |
| -------- | ---------------------------- |
| Iso8601  | `2026-12-07 14:05:09 +01:00` |
| American | `12/07/2026 02:05 PM +01:00` |
| European | `07.12.2026 14:05 +01:00`    |

#### Scenario: A timestamp is shown

- **WHEN** a part of the web-ui shows a point in time
- **THEN** it uses the timestamp-component, which gets the format of the user passed in and shows the timestamp in it

#### Scenario: No format is known

- **WHEN** the timestamp-component gets no format, because the user did not choose one or nobody is logged in
- **THEN** the timestamp is shown as `Iso8601`

### Requirement: A user chooses the language

A user SHALL be able to choose a culture as the language of the user-interface on the settings-page. The choice SHALL
be stored for the user. The choice SHALL NOT be applied to the user-interface yet.

#### Scenario: A language is chosen

- **WHEN** a user chooses a language on the settings-page
- **THEN** the culture-identifier of that language is stored for the user and shown as the chosen value again when
  the settings-page is opened the next time

### Requirement: A user chooses a default-container for new documents

A user SHALL be able to choose on the settings-page one container (a storage-location or a folder) as the
default-target for new documents, and to remove that choice again. Only a container which the user is allowed to
change SHALL be accepted.

#### Scenario: A default-container is chosen

- **WHEN** a user has a default-container
- **THEN** the list of the latest documents offers to upload a document, with the same icon as everywhere else, and
  the uploaded document is added to the default-container

#### Scenario: No default-container is chosen

- **WHEN** a user has no default-container, or the chosen one does not exist anymore or may not be changed by the
  user anymore
- **THEN** the list of the latest documents does not offer to upload a document
