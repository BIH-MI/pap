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

using AutoMapper.Configuration.Annotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace PAP.Web.Validators
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class AnyRequiredIfAttribute : ValidationAttribute, IClientModelValidator
    {
        /// <summary>
        /// Optional: Name of the dependent property. If null, the rule always applies.
        /// </summary>
        public string? DependentProperty { get; }

        /// <summary>
        /// Expected value of the dependent property.
        /// Special case: ‘__empty__’ means ‘Dependent is empty’.
        /// </summary>
        public object? ExpectedValue { get; }

        /// <summary>
        /// At least one of these properties must be ‘not empty’.
        /// (Property names relative to the same model)
        /// </summary>
        public string[] AnyOfProperties { get; }

        /// <param name="dependentProperty">Name of the dependency property (or null)</param>
        /// <param name="expectedValue">
        /// Expected value; use the string ‘__empty__’ for ‘empty’ (case-insensitive).
        /// </param>
        /// <param name="anyOfProperties">List of property names, at least one of which must be filled in</param>
        public AnyRequiredIfAttribute(string? dependentProperty, object? expectedValue, params string[] anyOfProperties)
            : base(() => "Field {0} is required.")
        {
            DependentProperty = dependentProperty;
            ExpectedValue = expectedValue;
            AnyOfProperties = anyOfProperties ?? Array.Empty<string>();
        }

        public override string FormatErrorMessage(string name)
        {
            var depName = DependentProperty ?? string.Empty;
            var expVal = ExpectedValue?.ToString() ?? string.Empty;
            var anyList = string.Join(", ", AnyOfProperties ?? []);

            return SafeFormat(ErrorMessageString ?? "Field {0} is required.", name, depName, expVal, anyList);
        }

        private string FormatErrorMessage(string name, string dependendName)
        {
            var depName = dependendName ?? string.Empty;
            var expVal = ExpectedValue?.ToString() ?? string.Empty;
            var anyList = string.Join(", ", AnyOfProperties ?? []);

            return SafeFormat(ErrorMessageString ?? "Field {0} is required.", name, depName, expVal, anyList);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (!ShouldEnforce(validationContext))
                return ValidationResult.Success;

            if (IsNonEmpty(value))
                return ValidationResult.Success;

            foreach (var propName in AnyOfProperties)
            {
                var prop = GetProperty(validationContext.ObjectType, propName);
                if (prop == null) continue;
                var val = prop.GetValue(validationContext.ObjectInstance);
                if (IsNonEmpty(val))
                    return ValidationResult.Success;
            }

            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        // -------- Helper --------

        private bool ShouldEnforce(ValidationContext ctx)
        {
            if (string.IsNullOrWhiteSpace(DependentProperty))
                return true; // no dependency, always check

            var prop = GetProperty(ctx.ObjectType, DependentProperty!);
            if (prop == null) return true; // conservatively assess

            var depVal = prop.GetValue(ctx.ObjectInstance);
            // Special case: Expected == "__empty__" means depVal must be empty
            if (ExpectedValue is string s && string.Equals(s, "__empty__", StringComparison.OrdinalIgnoreCase))
                return IsEmpty(depVal);

            // Normal comparison (case-insensitive via ToString, incl. bool/number)
            return ValuesEqual(depVal, ExpectedValue);
        }

        private static PropertyInfo? GetProperty(Type t, string name) =>
            t.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);

        private static bool ValuesEqual(object? a, object? b)
        {
            if (a is null && b is null) return true;
            if (a is null || b is null) return false;

            // exact same type to Equals
            if (a.GetType() == b.GetType()) return a.Equals(b);

            // try type conversion from a to b
            try
            {
                var converted = Convert.ChangeType(a, b.GetType(), CultureInfo.InvariantCulture);
                return Equals(converted, b);
            }
            catch
            {
                // fallback: string based comparison
                return string.Equals(a.ToString(), b.ToString(), StringComparison.OrdinalIgnoreCase);
            }
        }

        private static bool IsNonEmpty(object? v) => !IsEmpty(v);

        private static bool IsEmpty(object? v)
        {
            if (v is null) return true;

            switch (v)
            {
                case string s: return string.IsNullOrWhiteSpace(s);
                case IFormFile f: return f.Length <= 0;
                case IFormFileCollection fc: return fc.Count <= 0;
                case IEnumerable en:
                    foreach (var _ in en) return false; // min one element
                    return true;
            }

            /* numeric 0 */
            try
            {
                if (v is ValueType)
                {
                    var str = Convert.ToString(v, CultureInfo.InvariantCulture);
                    if (decimal.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out var n))
                        return n == 0m;
                }
            }
            catch { /* ignore */ }

            return false; // all other is filled
        }

        private static string SafeFormat(string template, params object[] args)
        {
            try { return string.Format(template, args); }
            catch { return template; }
        }

        private static string? ResolveDisplayName(Type objectType, string? propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return null;

            var prop = GetProperty(objectType, propertyName);
            if (prop == null)
                return propertyName;

            // [Display(Name = "...", ResourceType = ...)]
            var displayAttr = prop.GetCustomAttribute<DisplayAttribute>(inherit: true);
            var fromDisplay = displayAttr?.GetName();
            if (!string.IsNullOrEmpty(fromDisplay))
                return fromDisplay;

            // [DisplayName("...")]
            var displayNameAttr = prop.GetCustomAttribute<DisplayNameAttribute>(inherit: true);
            if (!string.IsNullOrEmpty(displayNameAttr?.DisplayName))
                return displayNameAttr!.DisplayName;

            // Fallback: Propertyname
            return propertyName;
        }


        // -------- Client (unobtrusive) --------

        public void AddValidation(ClientModelValidationContext context)
        {
            var attrs = context.Attributes;
            Merge(attrs, "data-val", "true");

            var dependendDisplayName = ResolveDisplayName(context.ModelMetadata.ContainerType!, DependentProperty);

            Merge(attrs, "data-val-anyrequiredif", FormatErrorMessage(context.ModelMetadata.GetDisplayName(), dependendDisplayName ?? ""));

            if (!string.IsNullOrWhiteSpace(DependentProperty))
                Merge(attrs, "data-val-anyrequiredif-dependendelement", DependentProperty!);

            if (ExpectedValue is not null)
                Merge(attrs, "data-val-anyrequiredif-expectedvalue", ExpectedValue.ToString()!);

            // List of Any-Properties comma seperated
            Merge(attrs, "data-val-anyrequiredif-any", string.Join(",", AnyOfProperties));
        }

        private static void Merge(IDictionary<string, string> dict, string key, string value)
        {
            if (!dict.ContainsKey(key)) dict.Add(key, value);
        }
    }
}
