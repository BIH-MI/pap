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

using PAPIntegration.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    public class DtoDecimalConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert)
        {
            if (typeToConvert == typeof(decimal))
                return true;

            var underlying = Nullable.GetUnderlyingType(typeToConvert);
            return underlying == typeof(decimal);
        }

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            if (typeToConvert == typeof(decimal))
                return new DecimalConverter();

            var underlying = Nullable.GetUnderlyingType(typeToConvert);
            if (underlying == typeof(decimal))
                return new NullableDecimalConverter();

            throw new NotSupportedException($"Type {typeToConvert} is not supported by {nameof(DtoDecimalConverterFactory)}.");
        }
    }
}
