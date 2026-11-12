using GRYLibrary.Core.APIServer.BaseServices;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Settings;
using OpenDMSBackend.Core.Constants;
using OpenDMSBackend.Core.Misc.Logger;
using OpenDMSBackend.Core.Model.BusinessTypes;
using OpenDMSBackend.Core.Services;
using Prometheus;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OpenDMSBackend.Core.BackgroundServices
{
    /// <summary>
    /// Calculates the business-metrics which describe the current state of the stored data.
    /// The cheap metrics (amounts) are calculated in every iteration; the expensive metrics (storage and data-quality) only once per <see cref="CodeUnitSpecificConstants.IntervalOfExpensiveMetricsCalculation"/>.
    /// The calculated values are only kept in memory; this service only reads from the persistence.
    /// </summary>
    public class MetricsService : IteratingBackgroundService, IMetricsService
    {
        public Gauge AmountOfNotDeletedDocuments { get; }
        public Gauge AmountOfSoftDeletedDocuments { get; }
        public Gauge AmountOfHardDeletedDocuments { get; }
        public Gauge AmountOfDocumentsWithoutExtractedText { get; }
        public Gauge AmountOfStorageLocations { get; }
        public Gauge AmountOfFolders { get; }
        public Gauge AmountOfTags { get; }
        public Gauge AmountOfMetadataFieldDefinitions { get; }
        public Gauge UsedStorage { get; }
        public Gauge UsedStorageByStorageLocation { get; }
        public Gauge UsedStorageOfOlderVersions { get; }
        public Gauge AmountOfDocumentsWithoutTags { get; }
        public Gauge AmountOfDocumentsWithoutMetadataValues { get; }

        private readonly IPersistence _Persistence;
        private readonly ITimeService _TimeService;
        private DateTimeOffset? _MomentOfLastExpensiveMetricsCalculation = null;
        private ISet<string> _StorageLocationIdsWithUsedStorageMetric = new HashSet<string>();

        /// <summary>Initializes a new instance of <see cref="MetricsService"/>.</summary>
        /// <param name="constants">Application-wide constants including the execution mode.</param>
        /// <param name="logger">The logger for diagnostic output.</param>
        /// <param name="persistence">The persistence service the metrics are read from.</param>
        /// <param name="timeService">The service used to decide whether the expensive metrics are due.</param>
        /// <param name="metricFactory">The factory which creates the metrics in the registry they are exported from.</param>
        public MetricsService(IApplicationConstants<CodeUnitSpecificConstants> constants, IMetricsServiceLog logger, IPersistence persistence, ITimeService timeService, IMetricFactory metricFactory) : base(constants.ExecutionMode, logger.Logger)
        {
            this.Enabled = true;
            this.AdditionalDelay = TimeSpan.FromSeconds(5);
            this._Persistence = persistence;
            this._TimeService = timeService;
            this.AmountOfNotDeletedDocuments = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameAmountOfNotDeletedDocuments, "Amount of documents which are neither soft-deleted nor hard-deleted");
            this.AmountOfSoftDeletedDocuments = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameAmountOfSoftDeletedDocuments, "Amount of documents which are soft-deleted but not hard-deleted");
            this.AmountOfHardDeletedDocuments = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameAmountOfHardDeletedDocuments, "Amount of documents which are hard-deleted");
            this.AmountOfDocumentsWithoutExtractedText = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameAmountOfDocumentsWithoutExtractedText, "Amount of not-deleted documents from which no text could be extracted");
            this.AmountOfStorageLocations = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameAmountOfStorageLocations, "Amount of storage-locations");
            this.AmountOfFolders = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameAmountOfFolders, "Amount of folders");
            this.AmountOfTags = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameAmountOfTags, "Amount of tags");
            this.AmountOfMetadataFieldDefinitions = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameAmountOfMetadataFieldDefinitions, "Amount of metadata-field-definitions");
            this.UsedStorage = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameUsedStorage, "Size of the content of all versions which are not hard-deleted in bytes");
            this.UsedStorageByStorageLocation = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameUsedStorageByStorageLocation, "Size of the content of all versions which are not hard-deleted in bytes per storage-location", new GaugeConfiguration() { LabelNames = new[] { CodeUnitSpecificConstants.MetricsLabelStorageLocationId } });
            this.UsedStorageOfOlderVersions = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameUsedStorageOfOlderVersions, "Size of the content of all versions which are neither the latest version nor hard-deleted in bytes");
            this.AmountOfDocumentsWithoutTags = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameAmountOfDocumentsWithoutTags, "Amount of not-deleted documents without any tag");
            this.AmountOfDocumentsWithoutMetadataValues = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameAmountOfDocumentsWithoutMetadataValues, "Amount of not-deleted documents without any metadata-value although their storage-location defines metadata-fields");
        }

        /// <summary>Calculates the cheap metrics and, if they are due, the expensive metrics.</summary>
        public void CalculateMetrics()
        {
            if (!this._Persistence.IsAvailable().Item1)
            {
                return;
            }
            this.RunCalculation(this.CalculateInventoryMetrics, "inventory-metrics");
            if (this.ExpensiveMetricsCalculationIsDue())
            {
                //the moment is set before the calculation on purpose, so that a failing calculation is not repeated in every iteration.
                this._MomentOfLastExpensiveMetricsCalculation = this._TimeService.GetCurrentLocalTimeAsDateTimeOffset();
                this.RunCalculation(this.CalculateExpensiveMetrics, "storage- and data-quality-metrics");
            }
        }

        private void RunCalculation(Action calculation, string nameOfMetrics)
        {
            try
            {
                calculation();
            }
            catch (Exception exception)
            {
                this._Logger.Log($"Error while calculating the {nameOfMetrics}", exception);
            }
        }

        private bool ExpensiveMetricsCalculationIsDue()
        {
            return this._MomentOfLastExpensiveMetricsCalculation == null || CodeUnitSpecificConstants.IntervalOfExpensiveMetricsCalculation <= this._TimeService.GetCurrentLocalTimeAsDateTimeOffset() - this._MomentOfLastExpensiveMetricsCalculation.Value;
        }

        private void CalculateInventoryMetrics()
        {
            InventoryStatistics statistics = this._Persistence.GetInventoryStatistics();
            this.AmountOfNotDeletedDocuments.Set(statistics.AmountOfNotDeletedDocuments);
            this.AmountOfSoftDeletedDocuments.Set(statistics.AmountOfSoftDeletedDocuments);
            this.AmountOfHardDeletedDocuments.Set(statistics.AmountOfHardDeletedDocuments);
            this.AmountOfDocumentsWithoutExtractedText.Set(statistics.AmountOfDocumentsWithoutExtractedText);
            this.AmountOfStorageLocations.Set(statistics.AmountOfStorageLocations);
            this.AmountOfFolders.Set(statistics.AmountOfFolders);
            this.AmountOfTags.Set(statistics.AmountOfTags);
            this.AmountOfMetadataFieldDefinitions.Set(statistics.AmountOfMetadataFieldDefinitions);
        }

        private void CalculateExpensiveMetrics()
        {
            IList<DocumentStatisticsEntry> entries = this._Persistence.GetDocumentStatisticsEntries().ToList();
            this.CalculateStorageMetrics(entries);
            this.CalculateDataQualityMetrics(entries);
        }

        private void CalculateStorageMetrics(IList<DocumentStatisticsEntry> entries)
        {
            this.UsedStorage.Set(entries.Sum(entry => entry.ContentSizeInBytes));
            this.UsedStorageOfOlderVersions.Set(entries.Where(entry => !entry.IsLatestVersion).Sum(entry => entry.ContentSizeInBytes));

            //every storage-location gets a value (also an empty one with 0 bytes), and the value of a storage-location which does not exist anymore is removed instead of being exported with its last value forever.
            IDictionary<string, long> usedStorageByStorageLocation = this._Persistence.GetAllStorageLocationIds().ToDictionary(storageLocationId => storageLocationId, storageLocationId => 0L);
            foreach (DocumentStatisticsEntry entry in entries.Where(entry => entry.StorageLocationId != null && usedStorageByStorageLocation.ContainsKey(entry.StorageLocationId)))
            {
                usedStorageByStorageLocation[entry.StorageLocationId!] += entry.ContentSizeInBytes;
            }
            foreach (string removedStorageLocationId in this._StorageLocationIdsWithUsedStorageMetric.Where(storageLocationId => !usedStorageByStorageLocation.ContainsKey(storageLocationId)))
            {
                this.UsedStorageByStorageLocation.RemoveLabelled(removedStorageLocationId);
            }
            foreach (KeyValuePair<string, long> usedStorage in usedStorageByStorageLocation)
            {
                this.UsedStorageByStorageLocation.WithLabels(usedStorage.Key).Set(usedStorage.Value);
            }
            this._StorageLocationIdsWithUsedStorageMetric = usedStorageByStorageLocation.Keys.ToHashSet();
        }

        private void CalculateDataQualityMetrics(IList<DocumentStatisticsEntry> entries)
        {
            IList<DocumentStatisticsEntry> notDeletedDocuments = entries.Where(entry => entry.IsLatestVersion && !entry.IsSoftDeleted).ToList();
            this.AmountOfDocumentsWithoutTags.Set(notDeletedDocuments.Count(entry => !entry.HasTags));
            this.AmountOfDocumentsWithoutMetadataValues.Set(notDeletedDocuments.Count(entry => entry.StorageLocationHasMetadataFieldDefinitions && !entry.HasMetadataValues));
        }

        protected override void Run()
        {
            this.CalculateMetrics();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                //add dispose logic here if required
            }
            base.Dispose(disposing);
        }
    }
}
