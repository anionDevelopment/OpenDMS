# web-ui-tables Specification

## Purpose

Keeps every table of the user-interface readable: every table shows lines which separate its cells from each other, so
that it stays clear which value belongs to which row and to which column.

## Requirements

### Requirement: A table shows lines which separate its cells

Every table of the web-ui SHALL show lines which separate its cells from each other. The lines SHALL be defined once
for all tables and SHALL take their color from the color-palette.

#### Scenario: An existing table is shown

- **WHEN** a page of the web-ui shows a table
- **THEN** every cell of that table is separated from its neighbor-cells by a line

#### Scenario: A new table is added

- **WHEN** a table is added to the web-ui
- **THEN** it shows the same lines between its cells without defining them itself
