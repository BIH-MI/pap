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
