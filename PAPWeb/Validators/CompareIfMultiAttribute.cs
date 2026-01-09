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

namespace PAP.Web.Validators
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class CompareIfMultiAttribute : CompareAttribute, IClientModelValidator
    {
        public string[] DependentProperties { get; }
        public string[] ExpectedValues { get; }

        public CompareIfMultiAttribute(string otherProperty, string[] dependentProperties, string[] expectedValues)
            : base(otherProperty)
        {
            if (dependentProperties.Length != expectedValues.Length)
                throw new ArgumentException("The number of dependent properties must match the number of expected values.");

            DependentProperties = dependentProperties;
            ExpectedValues = expectedValues;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var instance = validationContext.ObjectInstance;
            var objectType = validationContext.ObjectType;

            for (int i = 0; i < DependentProperties.Length; i++)
            {
                var propName = DependentProperties[i];
                var expectedValueRaw = ExpectedValues[i];

                var propInfo = objectType.GetProperty(propName);
                if (propInfo == null)
                    return new ValidationResult($"Unknown property: {propName}");

                var actualValue = propInfo.GetValue(instance);
                var targetType = Nullable.GetUnderlyingType(propInfo.PropertyType) ?? propInfo.PropertyType;

                object? expectedValue;
                try
                {
                    expectedValue = Convert.ChangeType(expectedValueRaw, targetType);
                }
                catch
                {
                    return new ValidationResult($"Invalid expected value '{expectedValueRaw}' for property '{propName}' of type '{targetType.Name}'.");
                }

                if (!object.Equals(actualValue, expectedValue))
                {
                    // Bedingung nicht erfüllt → kein Vergleich
                    return ValidationResult.Success;
                }
            }

            // Alle Bedingungen erfüllt → vergleichen
            return base.IsValid(value, validationContext);
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-compareifmulti", FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
            MergeAttribute(context.Attributes, "data-val-compareifmulti-other", OtherPropertyDisplayName ?? OtherProperty);

            MergeAttribute(context.Attributes, "data-val-compareifmulti-deps", string.Join(",", DependentProperties));
            MergeAttribute(context.Attributes, "data-val-compareifmulti-vals", string.Join(",", ExpectedValues));
        }

        private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (!attributes.ContainsKey(key))
                attributes.Add(key, value);
        }
    }
}