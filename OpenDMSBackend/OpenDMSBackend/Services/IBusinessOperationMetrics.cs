using System;
using System.Collections.Generic;

namespace OpenDMSBackend.Core.Services
{
    /// <summary>Records the metrics of business-operations at the moment they are executed. The recorded values are only kept in memory (they are not persisted), so they start again at zero when the application is restarted.</summary>
    public interface IBusinessOperationMetrics
    {
        /// <summary>Executes the given search and records its duration and whether it returned no result.</summary>
        /// <typeparam name="T">The type of a search-result.</typeparam>
        /// <param name="search">The search to execute.</param>
        /// <returns>The result of <paramref name="search"/>.</returns>
        public IList<T> MeasureSearch<T>(Func<IList<T>> search);

        /// <summary>Executes the given OCR-request and records that it is in progress, its duration and whether it failed. An exception of <paramref name="ocrRequest"/> is rethrown after it was recorded.</summary>
        /// <param name="ocrRequest">The OCR-request to execute.</param>
        /// <returns>The result of <paramref name="ocrRequest"/>.</returns>
        public string MeasureOCR(Func<string> ocrRequest);
    }
}
