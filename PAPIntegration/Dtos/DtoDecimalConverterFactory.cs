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
