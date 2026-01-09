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

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Validators
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class RequiredIfAnyAttribute : ValidationAttribute, IClientModelValidator
    {
        public string? DependentProperty { get; }
        public object? ExpectedValue { get; }
        public string[] AnyOfProperties { get; }

        /// <summary>
        /// Wenn dependentProperty==null, gilt die Regel immer (z. B. Description==null ⇒ AnyOf required).
        /// </summary>
        public RequiredIfAnyAttribute(string? dependentProperty, object? expectedValue, params string[] anyOfProperties)
        {
            DependentProperty = dependentProperty;
            ExpectedValue = expectedValue;
            AnyOfProperties = anyOfProperties ?? [];
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext ctx)
        {
            // 1️⃣ Wenn keine Abhängigkeit angegeben ⇒ prüfen, ob value leer ist
            bool condition =
                DependentProperty == null ||
                ValuesEqual(
                    ctx.ObjectType.GetProperty(DependentProperty)?.GetValue(ctx.ObjectInstance),
                    ExpectedValue);

            if (!condition) return ValidationResult.Success; // Bedingung nicht erfüllt → ok

            // 2️⃣ Wenn aktuelles Feld leer → prüfen, ob eines der anderen gefüllt ist
            if (IsEmpty(value))
            {
                foreach (var name in AnyOfProperties)
                {
                    var prop = ctx.ObjectType.GetProperty(name);
                    var val = prop?.GetValue(ctx.ObjectInstance);
                    if (!IsEmpty(val))
                        return ValidationResult.Success; // mind. eins gefüllt ⇒ ok
                }
                return new ValidationResult(ErrorMessage); // alles leer ⇒ Fehler
            }

            return ValidationResult.Success;
        }

        private static bool ValuesEqual(object? a, object? b)
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;
            return string.Equals(a.ToString(), b.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsEmpty(object? v)
        {
            if (v == null) return true;
            switch (v)
            {
                case string s: return string.IsNullOrWhiteSpace(s);
                case IEnumerable e: return !e.Cast<object>().Any();
                case IFormFile f: return f.Length == 0;
                case int i: return i == 0;
                default:
                    break;
            }
            return false;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            var attrs = context.Attributes;
            attrs["data-val"] = "true";
            attrs["data-val-requiredifany"] = ErrorMessage ?? "Field required.";
            if (DependentProperty != null)
            {
                attrs["data-val-requiredifany-dependendelement"] = DependentProperty;
                attrs["data-val-requiredifany-expectedvalue"] = ExpectedValue?.ToString()?.ToLower() ?? "";
            }
            attrs["data-val-requiredifany-any"] = string.Join(",", AnyOfProperties);
        }
    }

}
