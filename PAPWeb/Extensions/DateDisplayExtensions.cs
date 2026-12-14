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

using System.Globalization;

namespace PAP.Web.Extensions
{
    /// <summary>
    /// Dates as PAP shows them in the language of the user: German 23.07.2026 / 23. Juli 2026, English (British)
    /// 23/07/2026 / 23 July 2026. The UI culture "en" alone would format dates the US way (7/23/2026).
    /// </summary>
    public static class DateDisplayExtensions
    {
        private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");
        private static readonly CultureInfo British = CultureInfo.GetCultureInfo("en-GB");

        private static bool IsEnglish => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en";

        private static string Format(DateTimeOffset value, string german, string english) =>
            IsEnglish ? value.ToString(english, British) : value.ToString(german, German);

        /// <summary>23.07.2026 / 23/07/2026</summary>
        public static string ToDisplayDate(this DateTimeOffset value) => Format(value, "dd.MM.yyyy", "dd/MM/yyyy");

        /// <summary>23.07.2026 14:05(:09) / 23/07/2026 14:05(:09)</summary>
        public static string ToDisplayDateTime(this DateTimeOffset value, bool seconds = true) =>
            seconds ? Format(value, "dd.MM.yyyy HH:mm:ss", "dd/MM/yyyy HH:mm:ss") : Format(value, "dd.MM.yyyy HH:mm", "dd/MM/yyyy HH:mm");

        /// <summary>23. Juli 2026 / 23 July 2026</summary>
        public static string ToDisplayLongDate(this DateTimeOffset value) => Format(value, "dd. MMMM yyyy", "d MMMM yyyy");
    }
}
