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
    /// DifeSelectionOfCasesDto
    /// </summary>
    public class DifeSelectionOfCasesDto
    {
        /// <summary>
        /// Defines SelectedCases
        /// </summary>
        public enum SelectedCasesEnum
        {
            /// <summary>
            /// Enum EPICPotsdamFullCohort for value: EPIC_Potsdam_Full_Cohort
            /// </summary>
            EPICPotsdamFullCohort = 1,

            /// <summary>
            /// Enum EPICPotsdamSubCohort for value: EPIC_Potsdam_Sub_Cohort
            /// </summary>
            EPICPotsdamSubCohort = 2,

            /// <summary>
            /// Enum EPICPotsdamCaseCohort for value: EPIC_Potsdam_Case_Cohort
            /// </summary>
            EPICPotsdamCaseCohort = 3,

            /// <summary>
            /// Enum EPICPotsdamInterActPhysicalActivity for value: EPIC_Potsdam_InterAct_Physical_Activity
            /// </summary>
            EPICPotsdamInterActPhysicalActivity = 4,

            /// <summary>
            /// Enum ValidationStudyEPICPotsdamBaseline for value: Validation_Study_EPIC_Potsdam_Baseline
            /// </summary>
            ValidationStudyEPICPotsdamBaseline = 5,

            /// <summary>
            /// Enum EPICLongTermStudyBMBF20102012 for value: EPIC_Long_term_study_BMBF_2010_2012
            /// </summary>
            EPICLongTermStudyBMBF20102012 = 6,

            /// <summary>
            /// Enum EPICLongTermStudyBMBF2013 for value: EPIC_Long_term_study_BMBF_2013
            /// </summary>
            EPICLongTermStudyBMBF2013 = 7,

            /// <summary>
            /// Enum EPICDZD2014 for value: EPIC_DZD_2014
            /// </summary>
            EPICDZD2014 = 8,

            /// <summary>
            /// Enum Other for value: Other
            /// </summary>
            Other = 9
        }

        /// <summary>
        /// Returns a <see cref="SelectedCasesEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static SelectedCasesEnum SelectedCasesEnumFromString(string value)
        {
            if (value.Equals("EPIC_Potsdam_Full_Cohort"))
                return SelectedCasesEnum.EPICPotsdamFullCohort;

            if (value.Equals("EPIC_Potsdam_Sub_Cohort"))
                return SelectedCasesEnum.EPICPotsdamSubCohort;

            if (value.Equals("EPIC_Potsdam_Case_Cohort"))
                return SelectedCasesEnum.EPICPotsdamCaseCohort;

            if (value.Equals("EPIC_Potsdam_InterAct_Physical_Activity"))
                return SelectedCasesEnum.EPICPotsdamInterActPhysicalActivity;

            if (value.Equals("Validation_Study_EPIC_Potsdam_Baseline"))
                return SelectedCasesEnum.ValidationStudyEPICPotsdamBaseline;

            if (value.Equals("EPIC_Long_term_study_BMBF_2010_2012"))
                return SelectedCasesEnum.EPICLongTermStudyBMBF20102012;

            if (value.Equals("EPIC_Long_term_study_BMBF_2013"))
                return SelectedCasesEnum.EPICLongTermStudyBMBF2013;

            if (value.Equals("EPIC_DZD_2014"))
                return SelectedCasesEnum.EPICDZD2014;

            if (value.Equals("Other"))
                return SelectedCasesEnum.Other;

            throw new NotImplementedException($"Could not convert value to type SelectedCasesEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="SelectedCasesEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static SelectedCasesEnum? SelectedCasesEnumFromStringOrDefault(string value)
        {
            if (value.Equals("EPIC_Potsdam_Full_Cohort"))
                return SelectedCasesEnum.EPICPotsdamFullCohort;

            if (value.Equals("EPIC_Potsdam_Sub_Cohort"))
                return SelectedCasesEnum.EPICPotsdamSubCohort;

            if (value.Equals("EPIC_Potsdam_Case_Cohort"))
                return SelectedCasesEnum.EPICPotsdamCaseCohort;

            if (value.Equals("EPIC_Potsdam_InterAct_Physical_Activity"))
                return SelectedCasesEnum.EPICPotsdamInterActPhysicalActivity;

            if (value.Equals("Validation_Study_EPIC_Potsdam_Baseline"))
                return SelectedCasesEnum.ValidationStudyEPICPotsdamBaseline;

            if (value.Equals("EPIC_Long_term_study_BMBF_2010_2012"))
                return SelectedCasesEnum.EPICLongTermStudyBMBF20102012;

            if (value.Equals("EPIC_Long_term_study_BMBF_2013"))
                return SelectedCasesEnum.EPICLongTermStudyBMBF2013;

            if (value.Equals("EPIC_DZD_2014"))
                return SelectedCasesEnum.EPICDZD2014;

            if (value.Equals("Other"))
                return SelectedCasesEnum.Other;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="SelectedCasesEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string SelectedCasesEnumToJsonValue(SelectedCasesEnum? value)
        {
            if (value == SelectedCasesEnum.EPICPotsdamFullCohort)
                return "EPIC_Potsdam_Full_Cohort";

            if (value == SelectedCasesEnum.EPICPotsdamSubCohort)
                return "EPIC_Potsdam_Sub_Cohort";

            if (value == SelectedCasesEnum.EPICPotsdamCaseCohort)
                return "EPIC_Potsdam_Case_Cohort";

            if (value == SelectedCasesEnum.EPICPotsdamInterActPhysicalActivity)
                return "EPIC_Potsdam_InterAct_Physical_Activity";

            if (value == SelectedCasesEnum.ValidationStudyEPICPotsdamBaseline)
                return "Validation_Study_EPIC_Potsdam_Baseline";

            if (value == SelectedCasesEnum.EPICLongTermStudyBMBF20102012)
                return "EPIC_Long_term_study_BMBF_2010_2012";

            if (value == SelectedCasesEnum.EPICLongTermStudyBMBF2013)
                return "EPIC_Long_term_study_BMBF_2013";

            if (value == SelectedCasesEnum.EPICDZD2014)
                return "EPIC_DZD_2014";

            if (value == SelectedCasesEnum.Other)
                return "Other";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets SelectedCases
        /// </summary>
        [JsonPropertyName("selectedCases")]
        public List<DifeSelectionOfCasesDto.SelectedCasesEnum> SelectedCases { get; set; } = new();

        /// <summary>
        /// Gets or Sets OtherExplanation
        /// </summary>
        [JsonPropertyName("otherExplanation")]
        public string? OtherExplanation { get; set; }
    }
}