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

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PAPIntegration.Serialization
{
    public class NullableDecimalConverter : JsonConverter<decimal?>
    {
        public override decimal? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            // Rest identisch zur non-nullable Variante:
            if (reader.TokenType == JsonTokenType.Number)
            {
                if (reader.TryGetDecimal(out var dec))
                    return dec;

                var dbl = reader.GetDouble();
                return ClampToDecimal(dbl);
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                var raw = reader.GetString() ?? "0";

                if (decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var dec))
                    return dec;

                if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var dbl))
                    return ClampToDecimal(dbl);

                throw new JsonException($"Could not parse '{raw}' as decimal.");
            }

            throw new JsonException($"Unexpected token {reader.TokenType} when parsing decimal.");
        }

        private static decimal ClampToDecimal(double dbl)
        {
            if (dbl > (double)decimal.MaxValue)
                return decimal.MaxValue;

            if (dbl < (double)decimal.MinValue)
                return decimal.MinValue;

            return (decimal)dbl;
        }

        public override void Write(
            Utf8JsonWriter writer,
            decimal? value,
            JsonSerializerOptions options)
        {
            if (value is null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteNumberValue(value.Value);
        }
    }
}
