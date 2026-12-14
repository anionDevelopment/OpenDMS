# Metrics

OpenDMSBackend offers business-metrics in the [Prometheus exposition format](https://prometheus.io/docs/instrumenting/exposition_formats/).
They describe the stored data and the business-operations and are intended for administrators who monitor an installation.

## Endpoint

The metrics are available at `/API/Other/Maintenance/Metrics`.

- The endpoint is disabled by default. It is enabled when the backend is started for the first time with the commandline-parameter
  `InitialEnableEndpointMetricsValue` (see [CommandlineParameter](./CommandlineParameter.md)); afterwards the value is part of the
  configuration-file.
- The endpoint does not require authentication, because it is typically scraped by a technical user. Do not expose it to the internet
  without protection, for example by an access-rule in the reverse-proxy.

Besides the business-metrics described below, the endpoint also exports the general metrics of the used library
[prometheus-net](https://github.com/prometheus-net/prometheus-net) (for example the `process_*`- and `dotnet_*`-metrics) and, if enabled, the
http-metrics of the endpoints. Those are not described here.

## Overview

All business-metrics have the prefix `OpenDMSBackend_business_`. In the following tables this prefix is omitted.

| Metric                                   | Type                                | Unit    | Calculated           | Group                         |
| ---------------------------------------- | ----------------------------------- | ------- | -------------------- | ----------------------------- |
| `documents_not_deleted`                  | gauge                               | amount  | every 5 seconds      | [Inventory](#inventory)       |
| `documents_soft_deleted`                 | gauge                               | amount  | every 5 seconds      | [Inventory](#inventory)       |
| `documents_hard_deleted`                 | gauge                               | amount  | every 5 seconds      | [Inventory](#inventory)       |
| `storage_locations`                      | gauge                               | amount  | every 5 seconds      | [Inventory](#inventory)       |
| `folders`                                | gauge                               | amount  | every 5 seconds      | [Inventory](#inventory)       |
| `tags`                                   | gauge                               | amount  | every 5 seconds      | [Inventory](#inventory)       |
| `metadata_field_definitions`             | gauge                               | amount  | every 5 seconds      | [Inventory](#inventory)       |
| `used_storage_bytes`                     | gauge                               | bytes   | every 5 minutes      | [Storage](#storage)           |
| `used_storage_by_storage_location_bytes` | gauge (label `storage_location_id`) | bytes   | every 5 minutes      | [Storage](#storage)           |
| `used_storage_of_older_versions_bytes`   | gauge                               | bytes   | every 5 minutes      | [Storage](#storage)           |
| `documents_without_tags`                 | gauge                               | amount  | every 5 minutes      | [Data-quality](#data-quality) |
| `documents_without_metadata_values`      | gauge                               | amount  | every 5 minutes      | [Data-quality](#data-quality) |
| `search_duration_seconds`                | histogram                           | seconds | on every search      | [Search](#search)             |
| `searches_without_results_total`         | counter                             | amount  | on every search      | [Search](#search)             |
| `ocr_requests_in_progress`               | gauge                               | amount  | on every OCR-request | [OCR](#ocr)                   |
| `ocr_duration_seconds`                   | histogram                           | seconds | on every OCR-request | [OCR](#ocr)                   |
| `ocr_failures_total`                     | counter                             | amount  | on every OCR-request | [OCR](#ocr)                   |
| `documents_without_extracted_text`       | gauge                               | amount  | every 5 seconds      | [OCR](#ocr)                   |

## General behavior

- **Calculation from the stored data**: The gauges of the groups inventory, storage, data-quality and `documents_without_extracted_text`
  are calculated by the background-service `MetricsService`, which only reads from the persistence. The cheap ones are calculated every 5
  seconds, the expensive ones (storage and data-quality) only every 5 minutes, because they have to determine the content-size of every
  version and the storage-location of every document. Directly after the start of the backend all of them are calculated once. If the
  database is not available, the gauges keep their last value.
- **Measurement of operations**: The metrics of the groups search and OCR are recorded at the moment the operation is executed. They are
  only kept in memory and are not persisted, so counters and histograms start again at zero when the backend is restarted. Prometheus
  handles such a reset correctly when the functions `rate(...)` and `increase(...)` are used.
- **What a document is**: A document can consist of several versions. Wherever a metric counts documents, only the latest version of a
  document is counted. Wherever a metric sums up storage, every version is taken into account.
- **Deletion-states**: A soft-deleted document is only marked as deleted and keeps its content. A hard-deleted document has no content
  anymore; only its metadata-row is kept for traceability. If a document is soft-deleted and hard-deleted, it counts as hard-deleted.
  "Not deleted" means neither soft-deleted nor hard-deleted.

## Inventory

| Metric                       | Description                                                                                                               |
| ---------------------------- | ------------------------------------------------------------------------------------------------------------------------- |
| `documents_not_deleted`      | Amount of documents which are neither soft-deleted nor hard-deleted. This is the amount of documents the users work with. |
| `documents_soft_deleted`     | Amount of documents which are soft-deleted but not hard-deleted. They still use storage.                                  |
| `documents_hard_deleted`     | Amount of documents which are hard-deleted. They do not use storage for content anymore.                                  |
| `storage_locations`          | Amount of storage-locations.                                                                                              |
| `folders`                    | Amount of folders in all storage-locations.                                                                               |
| `tags`                       | Amount of tags, global tags and the personal tags of the users together.                                                  |
| `metadata_field_definitions` | Amount of metadata-fields which are defined in all storage-locations together.                                            |

Usage-examples:

- The growth of the inventory: `delta(OpenDMSBackend_business_documents_not_deleted[30d])`.
- A rising amount of soft-deleted documents indicates that documents are deleted but their retention-period has not ended yet, or that
  nobody cleans them up.

## Storage

The storage-metrics only take the binary-content of the versions into account. The previews, the database and the log-files are not
included. A version which is hard-deleted has no content anymore and is therefore not included.

| Metric                                   | Description                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| ---------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `used_storage_bytes`                     | Size of the content of all versions which are not hard-deleted, in bytes. Soft-deleted versions are included, because their content still exists.                                                                                                                                                                                                                                                                                                 |
| `used_storage_by_storage_location_bytes` | The same per storage-location. The label `storage_location_id` contains the id of the storage-location (not its name, because a name can change and can contain sensitive information). Every existing storage-location has a value, also an empty one with 0 bytes. The value of a storage-location which does not exist anymore is removed. Versions which are not contained in any storage-location are only included in `used_storage_bytes`. |
| `used_storage_of_older_versions_bytes`   | Size of the content of all versions which are neither the latest version of their document nor hard-deleted, in bytes. This is the storage which could be freed by removing the older versions.                                                                                                                                                                                                                                                   |

Usage-examples:

- The share of storage which is used by older versions: `OpenDMSBackend_business_used_storage_of_older_versions_bytes / OpenDMSBackend_business_used_storage_bytes`.
- The storage-locations which use the most storage: `topk(5, OpenDMSBackend_business_used_storage_by_storage_location_bytes)`.

## Data-quality

The data-quality-metrics only take not-deleted documents into account.

| Metric                              | Description                                                                                                                                                                                                                                                                     |
| ----------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `documents_without_tags`            | Amount of not-deleted documents to which no tag is assigned.                                                                                                                                                                                                                    |
| `documents_without_metadata_values` | Amount of not-deleted documents which hold no value for any metadata-field although the storage-location they are contained in defines at least one metadata-field. Documents in a storage-location without metadata-fields are not counted, because they can not hold a value. |

All metadata-fields are optional in OpenDMS, so these metrics do not indicate an error. They indicate documents which can probably not be
found by tags or metadata-values.

## Search

The search-metrics describe the search as the user experiences it: the duration includes the check of the permissions, and a search
counts as search without result if the user is not allowed to view any of the found documents. A search with an empty search-term is
not a search and is not recorded.

| Metric                           | Description                                                                                                                                                                                   |
| -------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `search_duration_seconds`        | Duration of searches in seconds. The buckets range from 0.01 seconds to about 20 seconds (exponential with factor 2). The amount of searches is available as `search_duration_seconds_count`. |
| `searches_without_results_total` | Amount of searches which returned no result.                                                                                                                                                  |

Usage-examples:

- The 95th percentile of the search-duration: `histogram_quantile(0.95, rate(OpenDMSBackend_business_search_duration_seconds_bucket[5m]))`.
- The share of searches without result: `rate(OpenDMSBackend_business_searches_without_results_total[1h]) / rate(OpenDMSBackend_business_search_duration_seconds_count[1h])`.
  A high share indicates that users do not find what they are looking for, for example because the OCR does not work.

## OCR

OpenDMSBackend uses an external OCR-service (see [OCR](./OCR.md)) to extract the text of a binary document (for example a pdf or an
image). The OCR runs synchronously while a document or a new version is uploaded; there is no queue. A text-document is read directly and
does not cause an OCR-request.

| Metric                             | Description                                                                                                                                                                                                              |
| ---------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `ocr_requests_in_progress`         | Amount of OCR-requests which are currently in progress. A value which stays high indicates a slow or hanging OCR-service.                                                                                                |
| `ocr_duration_seconds`             | Duration of OCR-requests in seconds, successful and failed ones. The buckets range from 0.1 seconds to about 200 seconds (exponential with factor 2).                                                                    |
| `ocr_failures_total`               | Amount of OCR-requests which failed, for example because the OCR-service was not reachable. The document is stored anyway, but without extracted text.                                                                   |
| `documents_without_extracted_text` | Amount of not-deleted documents from which no text could be extracted. This includes documents whose OCR-request failed, documents which could not be converted to a picture and documents which contain no text at all. |

Usage-examples:

- An alert for a failing OCR-service: `increase(OpenDMSBackend_business_ocr_failures_total[15m]) > 0`.
- The average duration of an OCR-request: `rate(OpenDMSBackend_business_ocr_duration_seconds_sum[1h]) / rate(OpenDMSBackend_business_ocr_duration_seconds_count[1h])`.
