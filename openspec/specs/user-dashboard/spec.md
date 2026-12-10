# user-dashboard Specification

## Purpose

Defines what the dashboard of the user-area tells a user about the content they can reach.

## Requirements

### Requirement: The dashboard shows what the user can access

The dashboard of the user-area SHALL show three figures about the logged-in user: the amount of documents the user
has access to, the amount of storage-locations the user has access to and the amount of storage-locations the user
is an owner of. It SHALL NOT show a greeting. Every figure SHALL be shown as a text which states what is counted and
the amount next to it.

#### Scenario: A user opens the dashboard

- **WHEN** a logged-in user opens the dashboard
- **THEN** the three figures are shown, each as a text followed by its amount

#### Scenario: A document must not be counted

- **WHEN** a document is deleted, is an outdated version or may not be viewed by the user
- **THEN** it is not part of the amount of documents the user has access to

#### Scenario: Content of other users

- **WHEN** a storage-location may not be viewed by the user
- **THEN** neither the storage-location nor its documents are part of the figures of that user
