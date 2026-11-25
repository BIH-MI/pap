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
    /// ProjectDetailsDto
    /// </summary>
    public class ProjectDetailsDto
    {
        /// <summary>
        /// Defines Department
        /// </summary>
        public enum DepartmentEnum
        {
            /// <summary>
            /// Enum _0100 for value: 0100
            /// </summary>
            _0100 = 1,

            /// <summary>
            /// Enum _0200 for value: 0200
            /// </summary>
            _0200 = 2,

            /// <summary>
            /// Enum _0300 for value: 0300
            /// </summary>
            _0300 = 3,

            /// <summary>
            /// Enum _0400 for value: 0400
            /// </summary>
            _0400 = 4,

            /// <summary>
            /// Enum _0500 for value: 0500
            /// </summary>
            _0500 = 5,

            /// <summary>
            /// Enum _0600 for value: 0600
            /// </summary>
            _0600 = 6,

            /// <summary>
            /// Enum _0700 for value: 0700
            /// </summary>
            _0700 = 7,

            /// <summary>
            /// Enum _0800 for value: 0800
            /// </summary>
            _0800 = 8,

            /// <summary>
            /// Enum _0900 for value: 0900
            /// </summary>
            _0900 = 9,

            /// <summary>
            /// Enum _1000 for value: 1000
            /// </summary>
            _1000 = 10,

            /// <summary>
            /// Enum _1100 for value: 1100
            /// </summary>
            _1100 = 11,

            /// <summary>
            /// Enum _1200 for value: 1200
            /// </summary>
            _1200 = 12,

            /// <summary>
            /// Enum _1300 for value: 1300
            /// </summary>
            _1300 = 13,

            /// <summary>
            /// Enum _1400 for value: 1400
            /// </summary>
            _1400 = 14,

            /// <summary>
            /// Enum _1500 for value: 1500
            /// </summary>
            _1500 = 15,

            /// <summary>
            /// Enum _1600 for value: 1600
            /// </summary>
            _1600 = 16,

            /// <summary>
            /// Enum _1700 for value: 1700
            /// </summary>
            _1700 = 17,

            /// <summary>
            /// Enum _1800 for value: 1800
            /// </summary>
            _1800 = 18,

            /// <summary>
            /// Enum _1900 for value: 1900
            /// </summary>
            _1900 = 19,

            /// <summary>
            /// Enum _2000 for value: 2000
            /// </summary>
            _2000 = 20,

            /// <summary>
            /// Enum _2100 for value: 2100
            /// </summary>
            _2100 = 21,

            /// <summary>
            /// Enum _2200 for value: 2200
            /// </summary>
            _2200 = 22,

            /// <summary>
            /// Enum _2300 for value: 2300
            /// </summary>
            _2300 = 23,

            /// <summary>
            /// Enum _2400 for value: 2400
            /// </summary>
            _2400 = 24,

            /// <summary>
            /// Enum _2500 for value: 2500
            /// </summary>
            _2500 = 25,

            /// <summary>
            /// Enum _2600 for value: 2600
            /// </summary>
            _2600 = 26,

            /// <summary>
            /// Enum _2700 for value: 2700
            /// </summary>
            _2700 = 27,

            /// <summary>
            /// Enum _2800 for value: 2800
            /// </summary>
            _2800 = 28,

            /// <summary>
            /// Enum _2900 for value: 2900
            /// </summary>
            _2900 = 29,

            /// <summary>
            /// Enum _3000 for value: 3000
            /// </summary>
            _3000 = 30,

            /// <summary>
            /// Enum _3100 for value: 3100
            /// </summary>
            _3100 = 31,

            /// <summary>
            /// Enum _3200 for value: 3200
            /// </summary>
            _3200 = 32,

            /// <summary>
            /// Enum _3300 for value: 3300
            /// </summary>
            _3300 = 33,

            /// <summary>
            /// Enum _3400 for value: 3400
            /// </summary>
            _3400 = 34,

            /// <summary>
            /// Enum _3500 for value: 3500
            /// </summary>
            _3500 = 35,

            /// <summary>
            /// Enum _3600 for value: 3600
            /// </summary>
            _3600 = 36,

            /// <summary>
            /// Enum _2316 for value: 2316
            /// </summary>
            _2316 = 37,

            /// <summary>
            /// Enum _2425 for value: 2425
            /// </summary>
            _2425 = 38,

            /// <summary>
            /// Enum _3700 for value: 3700
            /// </summary>
            _3700 = 39
        }

        /// <summary>
        /// Returns a <see cref="DepartmentEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static DepartmentEnum DepartmentEnumFromString(string value)
        {
            if (value.Equals("0100"))
                return DepartmentEnum._0100;

            if (value.Equals("0200"))
                return DepartmentEnum._0200;

            if (value.Equals("0300"))
                return DepartmentEnum._0300;

            if (value.Equals("0400"))
                return DepartmentEnum._0400;

            if (value.Equals("0500"))
                return DepartmentEnum._0500;

            if (value.Equals("0600"))
                return DepartmentEnum._0600;

            if (value.Equals("0700"))
                return DepartmentEnum._0700;

            if (value.Equals("0800"))
                return DepartmentEnum._0800;

            if (value.Equals("0900"))
                return DepartmentEnum._0900;

            if (value.Equals("1000"))
                return DepartmentEnum._1000;

            if (value.Equals("1100"))
                return DepartmentEnum._1100;

            if (value.Equals("1200"))
                return DepartmentEnum._1200;

            if (value.Equals("1300"))
                return DepartmentEnum._1300;

            if (value.Equals("1400"))
                return DepartmentEnum._1400;

            if (value.Equals("1500"))
                return DepartmentEnum._1500;

            if (value.Equals("1600"))
                return DepartmentEnum._1600;

            if (value.Equals("1700"))
                return DepartmentEnum._1700;

            if (value.Equals("1800"))
                return DepartmentEnum._1800;

            if (value.Equals("1900"))
                return DepartmentEnum._1900;

            if (value.Equals("2000"))
                return DepartmentEnum._2000;

            if (value.Equals("2100"))
                return DepartmentEnum._2100;

            if (value.Equals("2200"))
                return DepartmentEnum._2200;

            if (value.Equals("2300"))
                return DepartmentEnum._2300;

            if (value.Equals("2400"))
                return DepartmentEnum._2400;

            if (value.Equals("2500"))
                return DepartmentEnum._2500;

            if (value.Equals("2600"))
                return DepartmentEnum._2600;

            if (value.Equals("2700"))
                return DepartmentEnum._2700;

            if (value.Equals("2800"))
                return DepartmentEnum._2800;

            if (value.Equals("2900"))
                return DepartmentEnum._2900;

            if (value.Equals("3000"))
                return DepartmentEnum._3000;

            if (value.Equals("3100"))
                return DepartmentEnum._3100;

            if (value.Equals("3200"))
                return DepartmentEnum._3200;

            if (value.Equals("3300"))
                return DepartmentEnum._3300;

            if (value.Equals("3400"))
                return DepartmentEnum._3400;

            if (value.Equals("3500"))
                return DepartmentEnum._3500;

            if (value.Equals("3600"))
                return DepartmentEnum._3600;

            if (value.Equals("2316"))
                return DepartmentEnum._2316;

            if (value.Equals("2425"))
                return DepartmentEnum._2425;

            if (value.Equals("3700"))
                return DepartmentEnum._3700;

            throw new NotImplementedException($"Could not convert value to type DepartmentEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="DepartmentEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static DepartmentEnum? DepartmentEnumFromStringOrDefault(string value)
        {
            if (value.Equals("0100"))
                return DepartmentEnum._0100;

            if (value.Equals("0200"))
                return DepartmentEnum._0200;

            if (value.Equals("0300"))
                return DepartmentEnum._0300;

            if (value.Equals("0400"))
                return DepartmentEnum._0400;

            if (value.Equals("0500"))
                return DepartmentEnum._0500;

            if (value.Equals("0600"))
                return DepartmentEnum._0600;

            if (value.Equals("0700"))
                return DepartmentEnum._0700;

            if (value.Equals("0800"))
                return DepartmentEnum._0800;

            if (value.Equals("0900"))
                return DepartmentEnum._0900;

            if (value.Equals("1000"))
                return DepartmentEnum._1000;

            if (value.Equals("1100"))
                return DepartmentEnum._1100;

            if (value.Equals("1200"))
                return DepartmentEnum._1200;

            if (value.Equals("1300"))
                return DepartmentEnum._1300;

            if (value.Equals("1400"))
                return DepartmentEnum._1400;

            if (value.Equals("1500"))
                return DepartmentEnum._1500;

            if (value.Equals("1600"))
                return DepartmentEnum._1600;

            if (value.Equals("1700"))
                return DepartmentEnum._1700;

            if (value.Equals("1800"))
                return DepartmentEnum._1800;

            if (value.Equals("1900"))
                return DepartmentEnum._1900;

            if (value.Equals("2000"))
                return DepartmentEnum._2000;

            if (value.Equals("2100"))
                return DepartmentEnum._2100;

            if (value.Equals("2200"))
                return DepartmentEnum._2200;

            if (value.Equals("2300"))
                return DepartmentEnum._2300;

            if (value.Equals("2400"))
                return DepartmentEnum._2400;

            if (value.Equals("2500"))
                return DepartmentEnum._2500;

            if (value.Equals("2600"))
                return DepartmentEnum._2600;

            if (value.Equals("2700"))
                return DepartmentEnum._2700;

            if (value.Equals("2800"))
                return DepartmentEnum._2800;

            if (value.Equals("2900"))
                return DepartmentEnum._2900;

            if (value.Equals("3000"))
                return DepartmentEnum._3000;

            if (value.Equals("3100"))
                return DepartmentEnum._3100;

            if (value.Equals("3200"))
                return DepartmentEnum._3200;

            if (value.Equals("3300"))
                return DepartmentEnum._3300;

            if (value.Equals("3400"))
                return DepartmentEnum._3400;

            if (value.Equals("3500"))
                return DepartmentEnum._3500;

            if (value.Equals("3600"))
                return DepartmentEnum._3600;

            if (value.Equals("2316"))
                return DepartmentEnum._2316;

            if (value.Equals("2425"))
                return DepartmentEnum._2425;

            if (value.Equals("3700"))
                return DepartmentEnum._3700;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="DepartmentEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string DepartmentEnumToJsonValue(DepartmentEnum? value)
        {
            if (value == DepartmentEnum._0100)
                return "0100";

            if (value == DepartmentEnum._0200)
                return "0200";

            if (value == DepartmentEnum._0300)
                return "0300";

            if (value == DepartmentEnum._0400)
                return "0400";

            if (value == DepartmentEnum._0500)
                return "0500";

            if (value == DepartmentEnum._0600)
                return "0600";

            if (value == DepartmentEnum._0700)
                return "0700";

            if (value == DepartmentEnum._0800)
                return "0800";

            if (value == DepartmentEnum._0900)
                return "0900";

            if (value == DepartmentEnum._1000)
                return "1000";

            if (value == DepartmentEnum._1100)
                return "1100";

            if (value == DepartmentEnum._1200)
                return "1200";

            if (value == DepartmentEnum._1300)
                return "1300";

            if (value == DepartmentEnum._1400)
                return "1400";

            if (value == DepartmentEnum._1500)
                return "1500";

            if (value == DepartmentEnum._1600)
                return "1600";

            if (value == DepartmentEnum._1700)
                return "1700";

            if (value == DepartmentEnum._1800)
                return "1800";

            if (value == DepartmentEnum._1900)
                return "1900";

            if (value == DepartmentEnum._2000)
                return "2000";

            if (value == DepartmentEnum._2100)
                return "2100";

            if (value == DepartmentEnum._2200)
                return "2200";

            if (value == DepartmentEnum._2300)
                return "2300";

            if (value == DepartmentEnum._2400)
                return "2400";

            if (value == DepartmentEnum._2500)
                return "2500";

            if (value == DepartmentEnum._2600)
                return "2600";

            if (value == DepartmentEnum._2700)
                return "2700";

            if (value == DepartmentEnum._2800)
                return "2800";

            if (value == DepartmentEnum._2900)
                return "2900";

            if (value == DepartmentEnum._3000)
                return "3000";

            if (value == DepartmentEnum._3100)
                return "3100";

            if (value == DepartmentEnum._3200)
                return "3200";

            if (value == DepartmentEnum._3300)
                return "3300";

            if (value == DepartmentEnum._3400)
                return "3400";

            if (value == DepartmentEnum._3500)
                return "3500";

            if (value == DepartmentEnum._3600)
                return "3600";

            if (value == DepartmentEnum._2316)
                return "2316";

            if (value == DepartmentEnum._2425)
                return "2425";

            if (value == DepartmentEnum._3700)
                return "3700";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets SimpleProjectDescription
        /// </summary>
        [JsonPropertyName("simpleProjectDescription")]
        public string SimpleProjectDescription { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Department
        /// </summary>
        [JsonPropertyName("department")]
        public List<ProjectDetailsDto.DepartmentEnum> Department { get; set; } = new();

        /// <summary>
        /// Gets or Sets ScientificBackground
        /// </summary>
        [JsonPropertyName("scientificBackground")]
        public string ScientificBackground { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets HypothesisAndQuestionProjectGoals
        /// </summary>
        [JsonPropertyName("hypothesisAndQuestionProjectGoals")]
        public string HypothesisAndQuestionProjectGoals { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets MaterialAndMethods
        /// </summary>
        [JsonPropertyName("materialAndMethods")]
        public string MaterialAndMethods { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets ExecutiveSummaryUac
        /// </summary>
        [JsonPropertyName("executiveSummaryUac")]
        public string ExecutiveSummaryUac { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Literature
        /// </summary>
        [JsonPropertyName("literature")]
        public string Literature { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Biometric
        /// </summary>
        [JsonPropertyName("biometric")]
        public string Biometric { get; set; } = string.Empty;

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
    }
}