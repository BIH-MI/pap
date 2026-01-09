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
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace PAP.Web.Validators
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = true)]
    public class RequiredIfAttribute : ValidationAttribute, IClientModelValidator
    {
        public RequiredIfAttribute(string dependenProperty) : base(() => "Property {0} is required when {1} has no value")
        {
            dependenProperty = dependenProperty ?? throw new ArgumentNullException(nameof(dependenProperty));
            DependendPropertyName = dependenProperty;
        }

        public string DependendPropertyName { get; }
        public string DependendPropertyDisplayName { get; set; } = string.Empty;

        public bool BothValid { get; set; }

        public override string FormatErrorMessage(string name)
        {
            return string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, DependendPropertyDisplayName);
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            ArgumentNullException.ThrowIfNull(nameof(context));

            MergeAttribute(context.Attributes, "data-val", "true");

            var dependenProperty = context.ModelMetadata?.ContainerMetadata?.Properties[DependendPropertyName];
            DependendPropertyDisplayName = dependenProperty?.GetDisplayName() ?? "";

            var errorMessage = FormatErrorMessage(context.ModelMetadata!.GetDisplayName());
            MergeAttribute(context.Attributes, "data-val-requiredif", errorMessage);

            var dependendelement = DependendPropertyName;
            MergeAttribute(context.Attributes, "data-val-requiredif-dependendelement", dependendelement);

            MergeAttribute(context.Attributes, "data-val-requiredif-both", BothValid ? bool.TrueString.ToLower() : bool.FalseString.ToLower());
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            ArgumentNullException.ThrowIfNull(validationContext);

            var dependendPropertyInfo = validationContext.ObjectType.GetRuntimeProperty(DependendPropertyName);
            if (dependendPropertyInfo == null)
            {
                return new ValidationResult($"Unknown property {DependendPropertyName}");
            }

            DependendPropertyDisplayName = (dependendPropertyInfo.GetCustomAttributes(typeof(DisplayAttribute), true).FirstOrDefault() as DisplayAttribute)?.GetName() ?? "";
            object? dependendPropertyValue = dependendPropertyInfo.GetValue(validationContext.ObjectInstance, null);

            if (IsNullOrDefault(value) && !IsNullOrDefault(dependendPropertyValue))
            {
                return ValidationResult.Success;
            }
            else if (IsNullOrDefault(dependendPropertyValue) && !IsNullOrDefault(value))
            {
                return ValidationResult.Success;
            }
            else if (!IsNullOrDefault(value) && !IsNullOrDefault(dependendPropertyValue) && BothValid) // both are true
            {
                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult(ErrorMessage);
            }
        }

        /// <summary>
        /// oder mit getvalueor default??.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static bool IsNullOrDefault(object? value)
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
            if (!attributes.ContainsKey(key))
            {
                attributes.Add(key, value);
            }
        }
    }
}