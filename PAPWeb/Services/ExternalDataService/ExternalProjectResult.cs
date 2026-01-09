namespace PAP.Web.Services.ExternalDataService
{
    public class ExternalProjectResult<T>
    {
        /// <summary>
        /// The unique ID assigned by the external system.
        /// </summary>
        public string ExternalId { get; set; } = string.Empty;

        /// <summary>
        /// Indicates whether the operation was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Error message if <see cref="Success"/> = false.
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// The actual result object from the external system.
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// Optional additional data returned by the external system.
        /// </summary>
        public Dictionary<string, object>? Metadata { get; set; }
    }
}