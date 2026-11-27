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

using PAP.Resources;

namespace PAP.Web.Models.Mappers
{
    /// <summary>
    /// Localised display text of an enum value from <see cref="EnumResource"/> (key "EnumType_Value"); falls back to the
    /// value name. Every enum that is mapped to a text property of a view model goes through this method.
    /// </summary>
    public static class EnumText
    {
        public static string Of(Enum value)
        {
            var key = $"{value.GetType().Name}_{value}";
            return EnumResource.ResourceManager.GetString(key) ?? value.ToString();
        }

        /// <summary>Key/value pair of the value name and its display text, as used for select lists.</summary>
        public static KeyValuePair<string, string> Pair(Enum value) => new(value.ToString(), Of(value));

        /// <summary>All values of an enum as select list entries (value name → display text), in declaration order.</summary>
        public static IDictionary<string, string> Options<TEnum>() where TEnum : struct, Enum
            => Enum.GetValues<TEnum>().ToDictionary(v => v.ToString(), v => Of(v));
    }
}
