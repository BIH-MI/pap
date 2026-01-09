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

using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Validators
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class CompareIfAttribute(string otherProperty, string dependenProperty) : CompareAttribute(otherProperty)
    {
        public string DependendProperty { get; } = dependenProperty;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var dependentPropertyInfo = validationContext.ObjectType.GetProperty(DependendProperty);
            if (dependentPropertyInfo == null)
                return base.IsValid(value, validationContext);

            var dependentValue = dependentPropertyInfo.GetValue(validationContext.ObjectInstance);
            if (dependentValue is bool boolVal && boolVal)
            {
                return ValidationResult.Success;
            }

            return base.IsValid(value, validationContext);
        }
    }
}