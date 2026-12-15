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
using PAP.Web.Extensions;

namespace PAP.Web.Test.Shared
{
    /// <summary>Dates in the language of the user: German, or British English instead of the US format of "en".</summary>
    public class DateDisplayExtensionsTests
    {
        private static readonly DateTimeOffset Date = new(2026, 7, 3, 14, 5, 9, TimeSpan.Zero);

        private static T In<T>(string culture, Func<T> action)
        {
            var (ui, c) = (CultureInfo.CurrentUICulture, CultureInfo.CurrentCulture);
            try
            {
                CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture = new CultureInfo(culture);
                return action();
            }
            finally
            {
                (CultureInfo.CurrentUICulture, CultureInfo.CurrentCulture) = (ui, c);
            }
        }

        [Theory]
        [InlineData("de", "03.07.2026", "03.07.2026 14:05:09", "03.07.2026 14:05", "03. Juli 2026")]
        [InlineData("en", "03/07/2026", "03/07/2026 14:05:09", "03/07/2026 14:05", "3 July 2026")]
        public void Formats_FollowTheLanguage(string culture, string date, string dateTime, string shortDateTime, string longDate)
        {
            Assert.Equal(date, In(culture, () => Date.ToDisplayDate()));
            Assert.Equal(dateTime, In(culture, () => Date.ToDisplayDateTime()));
            Assert.Equal(shortDateTime, In(culture, () => Date.ToDisplayDateTime(seconds: false)));
            Assert.Equal(longDate, In(culture, () => Date.ToDisplayLongDate()));
        }
    }
}
