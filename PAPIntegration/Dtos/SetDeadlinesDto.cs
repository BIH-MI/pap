using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// SetDeadlinesDto
    /// </summary>
    public class SetDeadlinesDto
    {
        /// <summary>
        /// A map of due dates with their corresponding deadline values.
        /// </summary>
        /// <value>A map of due dates with their corresponding deadline values.</value>
        /* <example>{&quot;DUE_DAYS_FDPG_CHECK&quot;:null,&quot;DUE_DAYS_LOCATION_CHECK&quot;:null,&quot;DUE_DAYS_LOCATION_CONTRACTING&quot;:null,&quot;DUE_DAYS_EXPECT_DATA_DELIVERY&quot;:null,&quot;DUE_DAYS_DATA_CORRUPT&quot;:null,&quot;DUE_DAYS_FINISHED_PROJECT&quot;:null}</example> */
        [JsonPropertyName("deadlines")]
        public Object? Deadlines { get; set; }
    }
}