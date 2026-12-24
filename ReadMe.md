# OpenDMS

[![CodeFactor](https://www.codefactor.io/repository/github/aniondev/OpenDMS/badge/main)](https://www.codefactor.io/repository/github/aniondev/OpenDMS/overview/main)
![Line-coverage of the backend](./OpenDMSBackend/Other/Resources/TestCoverageBadges/badge_shieldsio_linecoverage_blue.svg)
![Line-coverage of the frontend](./OpenDMSFrontend/Other/Resources/TestCoverageBadges/badge_shieldsio_linecoverage_blue.svg)
![Lines of code](https://img.shields.io/tokei/lines/github/anionDev/OpenDMS)

## Purpose

`OpenDMS` is an open source document-management-system.

## Quick-start

See [the reference of the OpenDMS-codeunit](./OpenDMS/Other/Reference/ReferenceContent/index.md).

## Technical product reference

See the general [product reference](./Other/Reference/Reference.md).

## Features

See the [feature-list in the product reference](./Other/Reference/Reference.md#features).

## Getting Started

### Usage

OpenDMS is delivered as one OCI-image which contains the web-frontend and the backend. To run it you need a container-runtime, a
PostgreSQL- or MariaDB-database and a reverse-proxy which terminates TLS in front of it.

- [Usage of the container](./OpenDMS/Other/Reference/ReferenceContent/Articles/Usage.md): which ports it offers and which of them
  the reverse-proxy is supposed to forward to.
- [Example-deployment](./OpenDMS/Other/Reference/ReferenceContent/Examples/MinimalDockerComposeFile/ReadMe.md): a minimal
  docker-compose-file with a database, which can be started with `task BaseExampleStart`.
- [Commandline-parameter](./OpenDMSBackend/Other/Reference/ReferenceContent/Articles/CommandlineParameter.md): the values the
  configuration-file is seeded with on the first start, which the container takes as environment-variables of the same name.
- [Supported databases](./OpenDMSBackend/Other/Reference/ReferenceContent/Articles/SupportedDatabases.md).

The first user is the administrator `admin`, whose initial password is `admin` unless `InitialAdminPassword` was passed. Change it
after the first login.

## OWASP-Top-10-analysis

This section records the result of a security-analysis of this repository against the
[OWASP Top 10:2025](https://owasp.org/Top10/2025/), which is the current official release of that list. The analysis is a review
of the source-code, the configuration and the container-definition of this repository. It is not a penetration-test, so a finding
which could not be decided from the code is marked as such instead of being claimed.

The findings of this analysis and their current state are listed in the
[findings of the product reference](./Other/Reference/Reference.md#findings); the notes of a finding name its category.

### Scope and attack-surface

| Component                                                                                          | Exposure                             | Entry-points                                                                                                                                                                                                            |
| -------------------------------------------------------------------------------------------------- | ------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `OpenDMSFrontend` (angular-web-application, served by nginx)                                       | internet-exposed                     | every page of the web-UI; it holds the access-token of the user                                                                                                                                                         |
| `OpenDMSBackend` HTTP-API (`/API/v4/...`), proxied by nginx                                        | internet-exposed                     | document-upload and -download, search, tag- and metadata-operations, permission-management, login (`UserController/Login`), token-check (`UserController/TokenIsValid`), the whole OIDC-login-flow (`OIDCController/*`) |
| Maintenance-routes (`/API/Other/Maintenance/HealthCheck`, `.../Metrics`) and the api-specification | internet-exposed, unauthenticated    | health-check and api-specification are reachable without authentication; metrics are disabled by default                                                                                                                |
| nginx (`OpenDMS/OpenDMS/nginx.conf`)                                                               | internet-exposed                     | terminates the built-in port 443 and port 8080, proxies `/API/` to the backend on loopback                                                                                                                              |
| Import-directory of an import-definition (`ManagementService.ImportNewDocuments`)                  | internal-only                        | every file in the configured source-folder is imported, and the optional adapt-script of that import-definition is executed server-side in a V8-engine                                                                  |
| OCR-service and ai-summary-service (`OCRServiceClient`, `AISummaryServiceClient`)                  | outgoing to a configured third party | the content and the extracted text of every document leave the system towards the configured address                                                                                                                    |
| Database (PostgreSQL or MariaDB)                                                                   | internal-only                        | reached by the backend only                                                                                                                                                                                             |
| Build- and release-pipeline (`scbuildcodeunits`, `Dockerfile`)                                     | local-only / build-infrastructure    | base-images, apt-packages, nuget- and npm-packages, the `.deb` which is downloaded while building the image                                                                                                             |

### Assets and trust-boundaries

Sensitive assets: the stored documents and their ocr-content (regularly personal and financial data), the password-hashes of the
users, the access-tokens, the audit-log, the database-connection-string, the api-keys of the ocr- and the ai-service, and the
private key of the shipped tls-certificate.

The trust-boundaries which untrusted input crosses are: browser to nginx, nginx to the backend-api, the import-folder to the
background-service, the backend to the external ocr- and ai-service, and the ci-pipeline to the produced container-image. The
strongest boundary of the product is the permission-check in `BusinessLogicService`: the api-layer only authenticates and maps,
and every business-operation decides for itself whether the acting user may perform it.

## Build

This product requires to use `scbuildcodeunits` implemented/provided by [ScriptCollection](https://github.com/anionDev/ScriptCollection) to build the project.

## Changelog

See the [Changelog-folder](./Other/Resources/Changelog).

## Contribute

Contributions are always welcome.

See [Contributing.md](./Contributing.md) for information about that.

## Codeunits

- [OpenDMSBackend](./OpenDMSBackend/ReadMe.md): the api-server.
- [OpenDMSFrontend](./OpenDMSFrontend/ReadMe.md): the web-application.
- [OpenDMS](./OpenDMS/ReadMe.md): the container-image which contains both of them.

## Repository-structure

This product uses the [CommonProjectStructure](https://projects.aniondev.de/PublicProjects/Common/ProjectTemplates/-/blob/main/Conventions/RepositoryStructure/CommonProjectStructure/CommonProjectStructure.md) as repository-structure.

## Branching-system

This product follows the [GitFlowSimplified](https://projects.aniondev.de/PublicProjects/Common/ProjectTemplates/-/blob/main/Conventions/BranchingSystem/GitFlowSimplified/GitFlowSimplified.md)-branching-system.

## Versioning

This product follows the [SemVerPractise](https://projects.aniondev.de/PublicProjects/Common/ProjectTemplates/-/blob/main/Conventions/Versioning/SemVerPractise/SemVerPractise.md)-versioning-system.

## License

See [License.txt](./License.txt).
