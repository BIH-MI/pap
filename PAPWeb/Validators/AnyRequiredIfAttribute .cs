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
        /// Optional: Name der abhängigen Property. Wenn null, gilt die Regel immer.
        /// </summary>
        public string? DependentProperty { get; }

        /// <summary>
        /// Erwarteter Wert der abhängigen Property.
        /// Spezialfall: "__empty__" bedeutet "Dependent ist leer".
        /// </summary>
        public object? ExpectedValue { get; }

        /// <summary>
        /// Mindestens eine dieser Properties muss "nicht leer" sein.
        /// (Property-Namen relativ zum gleichen Model)
        /// </summary>
        public string[] AnyOfProperties { get; }

        /// <param name="dependentProperty">Name der Abhängigkeits-Property (oder null)</param>
        /// <param name="expectedValue">
        /// Erwarteter Wert; für "leer" den String "__empty__" verwenden (case-insensitive).
        /// </param>
        /// <param name="anyOfProperties">Liste von Property-Namen, von denen mind. eins befüllt sein muss</param>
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

            // Versuche sicher zu formatieren; wenn die Platzhalter nicht passen, gib die Vorlage zurück.
            return SafeFormat(ErrorMessageString ?? "Field {0} is required.", name, depName, expVal, anyList);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // 1) Bedingung prüfen (optional)
            if (!ShouldEnforce(validationContext))
                return ValidationResult.Success;

            // 2) Wenn das aktuelle Feld bereits befüllt ist → ok
            if (IsNonEmpty(value))
                return ValidationResult.Success;

            // 3) Sonst: AnyOfProperties – mind. eines muss befüllt sein
            foreach (var propName in AnyOfProperties)
            {
                var prop = GetProperty(validationContext.ObjectType, propName);
                if (prop == null) continue;
                var val = prop.GetValue(validationContext.ObjectInstance);
                if (IsNonEmpty(val))
                    return ValidationResult.Success;
            }

            // 4) Alles leer ⇒ Fehler
            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        // -------- Helper --------

        private bool ShouldEnforce(ValidationContext ctx)
        {
            if (string.IsNullOrWhiteSpace(DependentProperty))
                return true; // keine Abhängigkeit → immer prüfen

            var prop = GetProperty(ctx.ObjectType, DependentProperty!);
            if (prop == null) return true; // konservativ prüfen

            var depVal = prop.GetValue(ctx.ObjectInstance);
            // Sonderfall: Expected == "__empty__" → depVal muss leer sein
            if (ExpectedValue is string s && string.Equals(s, "__empty__", StringComparison.OrdinalIgnoreCase))
                return IsEmpty(depVal);

            // Normaler Vergleich (case-insensitive über ToString, inkl. bool/zahl)
            return ValuesEqual(depVal, ExpectedValue);
        }

        private static PropertyInfo? GetProperty(Type t, string name) =>
            t.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);

        private static bool ValuesEqual(object? a, object? b)
        {
            if (a is null && b is null) return true;
            if (a is null || b is null) return false;

            // exakt gleicher Typ → Equals
            if (a.GetType() == b.GetType()) return a.Equals(b);

            // versuche Typanpassung von a → Typ von b
            try
            {
                var converted = Convert.ChangeType(a, b.GetType(), CultureInfo.InvariantCulture);
                return Equals(converted, b);
            }
            catch
            {
                // fallback: string-basierter Vergleich
                return string.Equals(a.ToString(), b.ToString(), StringComparison.OrdinalIgnoreCase);
            }
        }

        // "Nicht leer" im generischen Sinn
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
                    foreach (var _ in en) return false; // hat mind. ein Element
                    return true;
            }

            // numerische 0?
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

            return false; // alles andere als "gefüllt" betrachten
        }

        // Sichere Formatierung: zähle Platzhalter und gib genug Args mit
        private static string SafeFormat(string template, params object[] args)
        {
            try { return string.Format(template, args); }
            catch { return template; } // Platzhalter passen nicht → Vorlage als Fallback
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

            // Liste der Any-Properties kommasepariert
            Merge(attrs, "data-val-anyrequiredif-any", string.Join(",", AnyOfProperties));
        }

        private static void Merge(IDictionary<string, string> dict, string key, string value)
        {
            if (!dict.ContainsKey(key)) dict.Add(key, value);
        }
    }
}
