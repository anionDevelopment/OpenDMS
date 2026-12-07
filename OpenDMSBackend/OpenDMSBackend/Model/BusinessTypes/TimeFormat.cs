namespace OpenDMSBackend.Core.Model.BusinessTypes
{
    /// <summary>The format in which a user wants timestamps to be shown in the user-interface. Every format is shown together with the offset of its time-zone.</summary>
    public enum TimeFormat
    {
        /// <summary>The date as year-month-day and the time in 24 hours with seconds, for example "2026-12-07 14:05:09 +01:00".</summary>
        Iso8601,
        /// <summary>The date as month/day/year and the time in 12 hours with am/pm, for example "12/07/2026 02:05 PM +01:00".</summary>
        American,
        /// <summary>The date as day.month.year and the time in 24 hours, for example "07.12.2026 14:05 +01:00".</summary>
        European
    }
}
