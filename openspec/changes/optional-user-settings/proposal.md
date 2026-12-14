# Proposal

## Why

Every setting of a user is optional, but the settings-page does not show that: a setting which the user never chose looks
exactly like one which the user set to the default, and a chosen value can not be removed again. A user can therefore
neither see which settings are their own decision nor return to "follow the default".

## What Changes

- The settings-page shows a setting which the user did not choose as not set, with a small text next to the control which
  names the default that applies instead.
- A setting which the user chose gets a small, discreet `unset`-button right of its control which removes the choice.
- No new api-endpoint is added: the existing endpoints which store a setting (`SetTheme`, `SetUserPreferences`) accept a
  missing value (`null`), which deletes the entry of the user for that setting in the database.
- **BREAKING**: `GetTheme` and `GetUserPreferences` return no value (`null`) for a setting which the user did not choose
  instead of the default. Which default applies is decided by the client.
- The language becomes a stored setting (table `UserSettingsCulture`), so that it behaves like the other settings. It is
  still not applied to the user-interface.
- The option `None` of the default-container is replaced by the `unset`-button, like for every other setting.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `user-settings`: every setting is optional, is shown as not set with its default and can be unset; the language is a
  stored setting.

## Impact

- Backend: `UserController` (`GetTheme`, `SetTheme`, `GetUserPreferences`, `SetUserPreferences`), `BusinessLogicService`,
  both persistences, a new migration and new sql-statements for PostgreSQL and MariaDB.
- Frontend: the settings-page, a new component for one row of the settings-page, `ThemeService`,
  `UserPreferencesService` and every place which reads the time-format of the user.
- The visual-regression-baselines of the settings-page change.
- The color-scheme-control (`@aniondev/ngx-darkmode-toggle-button`) always shows one of its three modes as chosen in the
  version which is used. As long as the color-scheme is not set it therefore shows the default-mode `system`, and the text
  next to it states that the setting is not set. Showing no chosen mode requires a version of that library which supports
  it.
