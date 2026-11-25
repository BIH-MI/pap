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

using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PAPIntegration.Serialization
{
    public class DtoEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
    {
        private readonly Func<string, TEnum>? _fromString;
        private readonly Func<TEnum, string>? _toJson;

        public DtoEnumConverter()
        {
            var enumType = typeof(TEnum);
            var declaringType = enumType.DeclaringType;

            if (declaringType == null)
                return;

            var fromMethod = declaringType.GetMethod(
                enumType.Name + "FromString",
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                types: new[] { typeof(string) },
                modifiers: null);

            if (fromMethod != null && fromMethod.ReturnType == enumType)
            {
                _fromString = (s) =>
                    (TEnum)fromMethod.Invoke(null, new object[] { s })!;
            }

            var toMethod = declaringType.GetMethod(
                enumType.Name + "ToJsonValue",
                BindingFlags.Public | BindingFlags.Static);

            if (toMethod != null && toMethod.ReturnType == typeof(string))
            {
                var paramType = toMethod.GetParameters().SingleOrDefault()?.ParameterType;

                _toJson = (value) =>
                {
                    object arg = value;
                    var underlying = Nullable.GetUnderlyingType(paramType ?? typeof(void));
                    if (underlying == enumType)
                    {
                        var nullableValue = (TEnum?)value;
                        arg = nullableValue!;
                    }

                    return (string)toMethod.Invoke(null, new[] { arg })!;
                };
            }
        }

        public override TEnum Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                throw new JsonException($"Cannot convert null to {typeof(TEnum).Name}");

            var str = reader.GetString();
            if (string.IsNullOrEmpty(str))
                throw new JsonException($"Cannot convert empty string to {typeof(TEnum).Name}");

            if (_fromString != null)
            {
                try
                {
                    return _fromString(str);
                }
                catch (Exception ex) when (ex is TargetInvocationException || ex is NotImplementedException)
                {
                    throw new JsonException(
                        $"Could not convert '{str}' to {typeof(TEnum).Name} via *FromString helper.",
                        ex);
                }
            }

            if (Enum.TryParse<TEnum>(str, ignoreCase: true, out var result))
                return result;

            throw new JsonException($"Could not convert '{str}' to enum {typeof(TEnum).Name}");
        }

        public override void Write(
            Utf8JsonWriter writer,
            TEnum value,
            JsonSerializerOptions options)
        {
            if (_toJson != null)
            {
                var str = _toJson(value);
                writer.WriteStringValue(str);
                return;
            }

            writer.WriteStringValue(value.ToString());
        }
    }
}
