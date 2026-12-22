# common-projects-structure-translations Specification

## Purpose

Defines how in-app texts of a codeunit, which are texts displayed to a user in the user-interface, are translated.
It applies to every codeunit which has such texts.

Terms:

- `desired-culture`: language and country, for example `de-DE`, `de-AT`, `fr-FR` or `en-US`.
- `language`: language without country, for example `de`, `fr` or `en`.
- `fallback-language`: the language `en`.
- `culture`: generic term for `desired-culture`, `language` and `fallback-language`.

## Requirements

### Requirement: The available cultures are complete

The fallback-language of a codeunit MUST be `en`, and every in-app text MUST be available in `en`.
For every available desired-culture, its language MUST be available on its own as well.

#### Scenario: A desired-culture is added

- **WHEN** the desired-culture `de-AT` is made available
- **THEN** the language `de` is available as well

### Requirement: The user can set the desired-culture

The codeunit MUST enable the user to set the desired-culture and MUST offer every available desired-culture for selection.

#### Scenario: The user selects a desired-culture

- **WHEN** the user selects one of the available desired-cultures
- **THEN** the in-app texts are displayed for this desired-culture

### Requirement: A displayed text is selected with a two-stage fallback

A text MUST be displayed in the desired-culture if available there, otherwise in the language of the desired-culture if available there, otherwise in the fallback-language.

#### Scenario: The text exists in the desired-culture

- **WHEN** the desired-culture is `de-AT` and the text is available in `de-AT`
- **THEN** the text of `de-AT` is displayed

#### Scenario: The text exists only in the language

- **WHEN** the desired-culture is `de-AT` and the text is not available in `de-AT` but in `de`
- **THEN** the text of `de` is displayed

#### Scenario: The text exists only in the fallback-language

- **WHEN** the desired-culture is `de-AT` and the text is available neither in `de-AT` nor in `de`
- **THEN** the text of `en` is displayed

### Requirement: The program uses exactly the translations of the translations-folder

After a successful build of the codeunit, the program MUST use exactly the translations which are in `<codeunit-folder>/Other/Resources/Translations`.
It MUST NOT use outdated, additional or deviating translations, and no translation of this folder may be missing.

#### Scenario: A translation was changed

- **WHEN** a translation in the translations-folder was added, changed or removed and the codeunit was built successfully
- **THEN** the program uses the changed state

### Requirement: CommonTasks.py maintains the translation-files

`<codeunit-folder>/Other/CommonTasks.py` MUST perform the following steps in this order:

1. Update `messages.xlf` so that it contains exactly the current in-app texts of the codeunit.
2. Create `messages.<culture>.xlf` for every available desired-culture and language if it does not exist.
3. Synchronize the XLF-files.

All XLF-files are located in `<codeunit-folder>/Other/Resources/Translations` and MUST have the XLIFF 2 format.

#### Scenario: A text is added or removed

- **WHEN** an in-app text was added to or removed from the codeunit and `CommonTasks.py` is executed
- **THEN** the corresponding translation-unit is added to or removed from `messages.xlf`

#### Scenario: A culture has no XLF-file yet

- **WHEN** a desired-culture or language is made available and `CommonTasks.py` is executed
- **THEN** its file `messages.<culture>.xlf` exists

### Requirement: The XLF-files are synchronized with messages.xlf

After the synchronization, every XLF-file in the translations-folder MUST have exactly the translation-units of `messages.xlf`, no more and no fewer.
The synchronization MUST keep existing translations of translation-units which remain.

#### Scenario: An XLF-file deviates from messages.xlf

- **WHEN** an XLF-file lacks a translation-unit of `messages.xlf` or has one which `messages.xlf` does not have
- **THEN** the synchronization adds the missing translation-unit or removes the surplus one

<!-- This file is generated. Do not modify. -->
