namespace OpenDMSBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for a string-value which is optional.</summary>
    public class OptionalStringValueDTO
    {
        /// <summary>The wrapped string-value, or <see langword="null"/> if there is none.</summary>
        public string? Value { get; set; }

        /// <summary>Initializes a new instance of <see cref="OptionalStringValueDTO"/>.</summary>
        /// <param name="value">The wrapped string-value, or <see langword="null"/> if there is none.</param>
        public OptionalStringValueDTO(string? value)
        {
            this.Value = value;
        }
    }
}
