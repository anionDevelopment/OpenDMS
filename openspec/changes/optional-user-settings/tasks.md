# Tasks

## 1. Backend

- [x] 1.1 Add the migration and the sql-statements for the table `UserSettingsCulture` and the statements which remove the
  color-scheme and the time-format of a user, for PostgreSQL and MariaDB
- [x] 1.2 Let both persistences get, set and remove the culture and remove the color-scheme and the time-format
- [x] 1.3 Let the business-logic return no value for a setting which is not set and remove a setting which is stored
  without a value; validate a culture-identifier
- [x] 1.4 Let `GetTheme`, `SetTheme`, `GetUserPreferences` and `SetUserPreferences` transport a missing value
- [x] 1.5 Extend the persistence-testcases: a setting is not set at first, can be unset and can be unset again

## 2. Frontend

- [x] 2.1 Add the component which shows one setting with its state (not set with default, or the `unset`-button)
- [x] 2.2 Use it for every setting of the settings-page and store the language
- [x] 2.3 Keep the color-scheme and the preferences as optional values in `ThemeService` and `UserPreferencesService` and
  apply the default where a value is needed
- [x] 2.4 Extend the unit-testcases and regenerate the visual-regression-baselines of the settings-page

## 3. Documentation

- [x] 3.1 Update the changelog
- [ ] 3.2 Show no chosen mode in the color-scheme-control while the color-scheme is not set, as soon as a version of
  `@aniondev/ngx-darkmode-toggle-button` which supports that is released
