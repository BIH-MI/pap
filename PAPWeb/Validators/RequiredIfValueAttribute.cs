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
using Microsoft.CodeAnalysis.Elfie.Model.Tree;
using Org.BouncyCastle.Asn1.X509.Qualified;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace PAP.Web.Validators
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = true)]
    public class RequiredIfValueAttribute(string dependenProperty, object? expectedValue) : ValidationAttribute(() => "Property {0} is required when {1} has not the value {2}"), IClientModelValidator
    {
        public object? ExpectedValue { get; } = expectedValue;
        private readonly string _dependenProperty = dependenProperty;
        public string DependendPropertyDisplayName { get; set; } = string.Empty;

        public override string FormatErrorMessage(string name)
        {
            return string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, DependendPropertyDisplayName, ExpectedValue);
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            ArgumentNullException.ThrowIfNull(nameof(context));

            MergeAttribute(context.Attributes, "data-val", "true");

            var dependendProperty = context.ModelMetadata?.ContainerMetadata?.Properties[_dependenProperty];
            DependendPropertyDisplayName = dependendProperty?.GetDisplayName() ?? "";

            var errorMessage = FormatErrorMessage(context!.ModelMetadata!.GetDisplayName());
            MergeAttribute(context.Attributes, "data-val-requiredifvalue", errorMessage);

            var dependendelement = _dependenProperty;
            MergeAttribute(context.Attributes, "data-val-requiredifvalue-dependendelement", dependendelement);

            string? expectedvalue;
            if (ExpectedValue is bool)
            {
                expectedvalue = (string?)ExpectedValue.ToString()!.ToLower();
            }
            else
            {
                expectedvalue = ExpectedValue != null ? ExpectedValue.ToString() : string.Empty;
            }

            MergeAttribute(context.Attributes, "data-val-requiredifvalue-expectedvalue", expectedvalue!);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            ArgumentNullException.ThrowIfNull(validationContext);

            var dependendPropertyInfo = validationContext.ObjectType.GetRuntimeProperty(_dependenProperty);
            if (dependendPropertyInfo == null)
            {
                return new ValidationResult($"Unknown property {dependendPropertyInfo}");
            }

            object? dependendPropertyValue = dependendPropertyInfo.GetValue(validationContext.ObjectInstance, null);
            var t = dependendPropertyValue?.GetType();

            if (typeof(IList).IsAssignableFrom(t)) // is of type list
            {
                var list = (IList)dependendPropertyValue!;
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i] != null && Convert.ChangeType(list[i]!, ExpectedValue!.GetType()).Equals(ExpectedValue) && IsNullOrEmpty(value))
                        return new ValidationResult(ErrorMessage);
                }

                // ExpectedValue not in list
                return ValidationResult.Success;
            }

            // not a list type in dependendproperty
            if ((IsNullOrEmpty(value) && AreValuesEqual(dependendPropertyValue!, ExpectedValue!)) || (IsNullOrEmpty(value) && !IsNullOrEmpty(dependendPropertyValue) && AreValuesEqual(dependendPropertyValue!, ExpectedValue!)))
            {
                return new ValidationResult(ErrorMessage);
            }
            else
            {
                return ValidationResult.Success;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value1"></param>
        /// <param name="value2"></param>
        /// <returns></returns>
        public static bool AreValuesEqual(object value1, object value2)
        {
            if (value1 == null && value2 == null) return true;
            if (value1 == null || value2 == null) return false;

            // Equal: equal types then compare normally
            if (value1.GetType() == value2.GetType())
                return value1.Equals(value2);

            // Type conversion: try to convert value1 to the type of value2
            try
            {
                var converted = Convert.ChangeType(value1, value2.GetType());
                return converted.Equals(value2);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static bool IsNullOrEmpty(object? value)
        {
            if (value is ValueType)
            {
                return Equals(value, Activator.CreateInstance(value.GetType()));
            }
            else
            {
                return value is null || (value is IEnumerable<object> && !(value as IEnumerable<object>)!.Any());
            }
        }

        private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key))
            {
                if (key.Contains("expectedvalue"))
                {
                    attributes.TryGetValue(key, out var currentValue);
                    attributes.Remove(key);
                    value = string.Join(",", currentValue, value);

                    attributes.Add(key, value);
                    return;
                }

                return;
            }

            attributes.Add(key, value);
        }
    }
}