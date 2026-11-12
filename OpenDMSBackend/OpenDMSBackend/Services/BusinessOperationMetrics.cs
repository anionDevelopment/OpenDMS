using OpenDMSBackend.Core.Constants;
using Prometheus;
using System;
using System.Collections.Generic;

namespace OpenDMSBackend.Core.Services
{
    public sealed class BusinessOperationMetrics : IBusinessOperationMetrics
    {
        /// <summary>The duration of searches. The buckets range from 10 milliseconds to about 20 seconds.</summary>
        public Histogram SearchDuration { get; }
        /// <summary>The amount of searches which returned no result for the searching user.</summary>
        public Counter SearchesWithoutResults { get; }
        /// <summary>The amount of OCR-requests which are currently in progress.</summary>
        public Gauge OCRRequestsInProgress { get; }
        /// <summary>The duration of OCR-requests (successful and failed ones). The buckets range from 100 milliseconds to about 200 seconds.</summary>
        public Histogram OCRDuration { get; }
        /// <summary>The amount of OCR-requests which failed.</summary>
        public Counter OCRFailures { get; }

        /// <summary>Initializes a new instance of <see cref="BusinessOperationMetrics"/>.</summary>
        /// <param name="metricFactory">The factory which creates the metrics in the registry they are exported from.</param>
        public BusinessOperationMetrics(IMetricFactory metricFactory)
        {
            this.SearchDuration = metricFactory.CreateHistogram(CodeUnitSpecificConstants.MetricsNameSearchDuration, "Duration of searches in seconds", new HistogramConfiguration() { Buckets = Histogram.ExponentialBuckets(0.01, 2, 12) });
            this.SearchesWithoutResults = metricFactory.CreateCounter(CodeUnitSpecificConstants.MetricsNameSearchesWithoutResults, "Amount of searches which returned no result for the searching user");
            this.OCRRequestsInProgress = metricFactory.CreateGauge(CodeUnitSpecificConstants.MetricsNameOCRRequestsInProgress, "Amount of OCR-requests which are currently in progress");
            this.OCRDuration = metricFactory.CreateHistogram(CodeUnitSpecificConstants.MetricsNameOCRDuration, "Duration of OCR-requests in seconds", new HistogramConfiguration() { Buckets = Histogram.ExponentialBuckets(0.1, 2, 12) });
            this.OCRFailures = metricFactory.CreateCounter(CodeUnitSpecificConstants.MetricsNameOCRFailures, "Amount of OCR-requests which failed");
        }

        /// <inheritdoc />
        public IList<T> MeasureSearch<T>(Func<IList<T>> search)
        {
            IList<T> result;
            using (this.SearchDuration.NewTimer())
            {
                result = search();
            }
            if (result.Count == 0)
            {
                this.SearchesWithoutResults.Inc();
            }
            return result;
        }

        /// <inheritdoc />
        public string MeasureOCR(Func<string> ocrRequest)
        {
            using (this.OCRRequestsInProgress.TrackInProgress())
            using (this.OCRDuration.NewTimer())
            {
                try
                {
                    return ocrRequest();
                }
                catch
                {
                    this.OCRFailures.Inc();
                    throw;
                }
            }
        }
    }
}
