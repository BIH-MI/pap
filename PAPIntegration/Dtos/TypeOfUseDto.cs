// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// TypeOfUseDto
    /// </summary>
    public class TypeOfUseDto
    {
        /// <summary>
        /// Defines Usage
        /// </summary>
        public enum UsageEnum
        {
            /// <summary>
            /// Enum DISTRIBUTED for value: DISTRIBUTED
            /// </summary>
            DISTRIBUTED = 1,

            /// <summary>
            /// Enum CENTRALIZED for value: CENTRALIZED
            /// </summary>
            CENTRALIZED = 2,

            /// <summary>
            /// Enum BIOSAMPLE for value: BIOSAMPLE
            /// </summary>
            BIOSAMPLE = 3
        }

        /// <summary>
        /// Returns a <see cref="UsageEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static UsageEnum UsageEnumFromString(string value)
        {
            if (value.Equals("DISTRIBUTED"))
                return UsageEnum.DISTRIBUTED;

            if (value.Equals("CENTRALIZED"))
                return UsageEnum.CENTRALIZED;

            if (value.Equals("BIOSAMPLE"))
                return UsageEnum.BIOSAMPLE;

            throw new NotImplementedException($"Could not convert value to type UsageEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="UsageEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static UsageEnum? UsageEnumFromStringOrDefault(string value)
        {
            if (value.Equals("DISTRIBUTED"))
                return UsageEnum.DISTRIBUTED;

            if (value.Equals("CENTRALIZED"))
                return UsageEnum.CENTRALIZED;

            if (value.Equals("BIOSAMPLE"))
                return UsageEnum.BIOSAMPLE;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="UsageEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string UsageEnumToJsonValue(UsageEnum? value)
        {
            if (value == UsageEnum.DISTRIBUTED)
                return "DISTRIBUTED";

            if (value == UsageEnum.CENTRALIZED)
                return "CENTRALIZED";

            if (value == UsageEnum.BIOSAMPLE)
                return "BIOSAMPLE";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Defines DifeUsage
        /// </summary>
        public enum DifeUsageEnum
        {
            /// <summary>
            /// Enum DATASHIELD for value: DATA_SHIELD
            /// </summary>
            DATASHIELD = 1,

            /// <summary>
            /// Enum EXTERNALSR for value: EXTERNAL_SR
            /// </summary>
            EXTERNALSR = 2,

            /// <summary>
            /// Enum INTERNALSR for value: INTERNAL_SR
            /// </summary>
            INTERNALSR = 3
        }

        /// <summary>
        /// Returns a <see cref="DifeUsageEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static DifeUsageEnum DifeUsageEnumFromString(string value)
        {
            if (value.Equals("DATA_SHIELD"))
                return DifeUsageEnum.DATASHIELD;

            if (value.Equals("EXTERNAL_SR"))
                return DifeUsageEnum.EXTERNALSR;

            if (value.Equals("INTERNAL_SR"))
                return DifeUsageEnum.INTERNALSR;

            throw new NotImplementedException($"Could not convert value to type DifeUsageEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="DifeUsageEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static DifeUsageEnum? DifeUsageEnumFromStringOrDefault(string value)
        {
            if (value.Equals("DATA_SHIELD"))
                return DifeUsageEnum.DATASHIELD;

            if (value.Equals("EXTERNAL_SR"))
                return DifeUsageEnum.EXTERNALSR;

            if (value.Equals("INTERNAL_SR"))
                return DifeUsageEnum.INTERNALSR;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="DifeUsageEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string DifeUsageEnumToJsonValue(DifeUsageEnum? value)
        {
            if (value == DifeUsageEnum.DATASHIELD)
                return "DATA_SHIELD";

            if (value == DifeUsageEnum.EXTERNALSR)
                return "EXTERNAL_SR";

            if (value == DifeUsageEnum.INTERNALSR)
                return "INTERNAL_SR";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Defines PseudonymizationInfo
        /// </summary>
        public enum PseudonymizationInfoEnum
        {
            /// <summary>
            /// Enum EnableRecordLinkage for value: enableRecordLinkage
            /// </summary>
            EnableRecordLinkage = 1,

            /// <summary>
            /// Enum SiteGroupingEnabled for value: siteGroupingEnabled
            /// </summary>
            SiteGroupingEnabled = 2,

            /// <summary>
            /// Enum NamedSiteVariable for value: namedSiteVariable
            /// </summary>
            NamedSiteVariable = 3
        }

        /// <summary>
        /// Returns a <see cref="PseudonymizationInfoEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static PseudonymizationInfoEnum PseudonymizationInfoEnumFromString(string value)
        {
            if (value.Equals("enableRecordLinkage"))
                return PseudonymizationInfoEnum.EnableRecordLinkage;

            if (value.Equals("siteGroupingEnabled"))
                return PseudonymizationInfoEnum.SiteGroupingEnabled;

            if (value.Equals("namedSiteVariable"))
                return PseudonymizationInfoEnum.NamedSiteVariable;

            throw new NotImplementedException($"Could not convert value to type PseudonymizationInfoEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="PseudonymizationInfoEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static PseudonymizationInfoEnum? PseudonymizationInfoEnumFromStringOrDefault(string value)
        {
            if (value.Equals("enableRecordLinkage"))
                return PseudonymizationInfoEnum.EnableRecordLinkage;

            if (value.Equals("siteGroupingEnabled"))
                return PseudonymizationInfoEnum.SiteGroupingEnabled;

            if (value.Equals("namedSiteVariable"))
                return PseudonymizationInfoEnum.NamedSiteVariable;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="PseudonymizationInfoEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string PseudonymizationInfoEnumToJsonValue(PseudonymizationInfoEnum? value)
        {
            if (value == PseudonymizationInfoEnum.EnableRecordLinkage)
                return "enableRecordLinkage";

            if (value == PseudonymizationInfoEnum.SiteGroupingEnabled)
                return "siteGroupingEnabled";

            if (value == PseudonymizationInfoEnum.NamedSiteVariable)
                return "namedSiteVariable";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets Usage
        /// </summary>
        [JsonPropertyName("usage")]
        public List<TypeOfUseDto.UsageEnum> Usage { get; set; } = new();

        /// <summary>
        /// Gets or Sets DifeUsage
        /// </summary>
        [JsonPropertyName("difeUsage")]
        public List<TypeOfUseDto.DifeUsageEnum> DifeUsage { get; set; } = new();

        /// <summary>
        /// Gets or Sets PseudonymizationInfo
        /// </summary>
        [JsonPropertyName("pseudonymizationInfo")]
        public List<TypeOfUseDto.PseudonymizationInfoEnum> PseudonymizationInfo { get; set; } = new();

        /// <summary>
        /// Gets or Sets PseudonymizationInfoTexts
        /// </summary>
        [JsonPropertyName("pseudonymizationInfoTexts")]
        public Object PseudonymizationInfoTexts { get; set; } = new();

        /// <summary>
        /// _id to be used for adding tasks. Changes will be ignored
        /// </summary>
        /// <value>_id to be used for adding tasks. Changes will be ignored</value>
        [JsonPropertyName("_id")]
        public string? Id { get; set; }

        /// <summary>
        /// Changes will be ignored
        /// </summary>
        /// <value>Changes will be ignored</value>
        [JsonPropertyName("isDone")]
        public bool? IsDone { get; set; }

        /// <summary>
        /// Gets or Sets DataPrivacyExtra
        /// </summary>
        [JsonPropertyName("dataPrivacyExtra")]
        public string? DataPrivacyExtra { get; set; }

        /// <summary>
        /// Gets or Sets TargetFormat
        /// </summary>
        [JsonPropertyName("targetFormat")]
        public string? TargetFormat { get; set; }

        /// <summary>
        /// Gets or Sets TargetFormatOther
        /// </summary>
        [JsonPropertyName("targetFormatOther")]
        public string? TargetFormatOther { get; set; }
    }
}