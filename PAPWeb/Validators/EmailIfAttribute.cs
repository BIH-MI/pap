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
using Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.Mapping;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace PAP.Web.Validators
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class NoEmailIfAttribute : ValidationAttribute, IClientModelValidator
    {
        public NoEmailIfAttribute(string dependenProperty) : base(() => "Property {0} has to be an email when {1} is true")
        {
            dependenProperty = dependenProperty ?? throw new ArgumentNullException(nameof(dependenProperty));
            DependendPropertyName = dependenProperty;
        }

        public string DependendPropertyName { get; }
        public string DependendPropertyDisplayName { get; set; } = string.Empty;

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
            MergeAttribute(context.Attributes, "data-val-noemailif", errorMessage);

            var dependendelement = DependendPropertyName;
            MergeAttribute(context.Attributes, "data-val-noemailif-dependendelement", dependendelement);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            ArgumentNullException.ThrowIfNull(validationContext);

            var dependendPropertyInfo = validationContext.ObjectType.GetRuntimeProperty(DependendPropertyName);
            if (dependendPropertyInfo == null)
            {
                return new ValidationResult($"Unknown property {DependendPropertyName}");
            }

            object? dependendPropertyValue = dependendPropertyInfo.GetValue(validationContext.ObjectInstance, null);

            // must be a bool value here
            if (dependendPropertyValue is bool val)
            {
                try
                {
                    _ = value != null ? new System.Net.Mail.MailAddress(value.ToString()!) : throw new FormatException();
                    return val ? new ValidationResult(ErrorMessage) : ValidationResult.Success;
                }
                catch
                {
                    return val ? ValidationResult.Success : new ValidationResult(ErrorMessage);
                }
            }

            return new ValidationResult(ErrorMessage);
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