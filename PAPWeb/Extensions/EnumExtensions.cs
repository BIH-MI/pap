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

using PAP.Domain.Models.PAP.Request;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PAP.Web.Extensions
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum enumValue)
        {
            return enumValue.GetType()
              .GetMember(enumValue.ToString())[0]
              .GetCustomAttribute<DisplayAttribute>()
              ?.GetName() ?? enumValue.ToString();
        }

        /// <summary>
        /// Gets an attribute on an enum field value
        /// </summary>
        /// <typeparam name="T">The type of the attribute you want to retrieve</typeparam>
        /// <param name="enumVal">The enum value</param>
        /// <returns>The attribute of type T that exists on the enum value</returns>
        /// <example>string desc = myEnumVariable.GetAttributeOfType<DescriptionAttribute>().Description;</example>
        public static IEnumerable<T>? GetAttributeOfType<T>(this Enum enumVal) where T : Attribute
        {
            var type = enumVal.GetType();
            var memInfo = type.GetMember(enumVal.ToString());
            var attributes = memInfo[0].GetCustomAttributes(typeof(T), false)
                                       .Cast<T>();
            return attributes.Any() ? attributes : null;
        }

        public static TEnum? GetEnumForValue<TEnum>(string value) where TEnum : struct, Enum
        {
            return (TEnum)Enum.Parse(typeof(TEnum), value, true);
        }

        public static IEnumerable<TEnum> GetValuesForTenant<TEnum>(string tenant) where TEnum : struct, Enum
        {
            return Enum.GetValues(typeof(TEnum))
                   .Cast<TEnum>()
                   .Where(e =>
                   {
                       var attributes = (e as Enum)?.GetAttributeOfType<ForTenantAttribute>();
                       return attributes?.Any(a => a.Tenant.Equals(tenant, StringComparison.CurrentCultureIgnoreCase)) ?? false;
                   });
        }
    }
}