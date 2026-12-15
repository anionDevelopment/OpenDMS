## 1. Backend

- [x] 1.1 Add `Migration000008` (PostgreSQL and MariaDB) with the table `UserAccessTokens` including the two permissions.
- [x] 1.2 Add the business-type, the statements, the persistence (database and transient) and the business-logic.
- [x] 1.3 Add the actions `GenerateAccessToken`, `GetAccessTokens` and `DeleteAccessToken` to the `UserController`.
- [x] 1.4 Add `OpenDMSAuthenticationMiddleware` and `OpenDMSAuthorizationMiddleware` and mark the `UserController` with `NotAccessibleWithUserAccessToken`.
- [x] 1.5 Mark the actions with `ReadOnlyOperation` and `RetrievesSensitiveData`.
- [x] 1.6 Add tests (persistence, middlewares, marking of the actions).

## 2. Frontend

- [x] 2.1 Add the `access-tokens`-component with the checkboxes and the table to the settings-page, including tests.
- [x] 2.2 Regenerate the api-client and the visual-regression-baselines of the settings-page.

## 3. Documentation and verification

- [x] 3.1 Update the changelog and the feature-table.
- [x] 3.2 Update `packages.lock.json` of both projects (requires the released GRYLibrary v2.1.18).
- [x] 3.3 Run the build-pipeline of the repository and the task `Translate`.
