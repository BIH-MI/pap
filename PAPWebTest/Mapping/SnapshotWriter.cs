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

using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace PAP.Web.Test.Mapping
{
    /// <summary>
    /// Writes a stable, human-readable text representation of a mapping result. Properties are sorted by name, getters
    /// that throw are recorded instead of failing, cycles are cut and timestamps close to "now" are normalised.
    /// </summary>
    public static class SnapshotWriter
    {
        private const int MaxDepth = 6;

        /// <summary>
        /// Runs all variants of a mapping case under the German culture (as used for the localised texts) and returns
        /// the snapshot text with one section per variant. Set <c>PAP_SNAPSHOT_DEBUG</c> to a file path to log the full
        /// exceptions.
        /// </summary>
        public static string Run(IEnumerable<(string Label, Func<object?> Map)> variants)
        {
            var previousCulture = CultureInfo.CurrentCulture;
            var previousUiCulture = CultureInfo.CurrentUICulture;
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo("de-DE");
            try
            {
                var builder = new StringBuilder();
                foreach (var (label, map) in variants)
                {
                    builder.Append("## ").Append(label).Append('\n');
                    string text;
                    try
                    {
                        text = Write(map());
                    }
                    catch (Exception exception)
                    {
                        text = WriteException(exception);
                        if (Environment.GetEnvironmentVariable("PAP_SNAPSHOT_DEBUG") is { } debugFile)
                            File.AppendAllText(debugFile, $"=== {label}\n{exception}\n\n");
                    }
                    builder.Append(text).Append("\n\n");
                }
                return builder.ToString();
            }
            finally
            {
                CultureInfo.CurrentCulture = previousCulture;
                CultureInfo.CurrentUICulture = previousUiCulture;
            }
        }

        public static string Write(object? value)
        {
            var builder = new StringBuilder();
            WriteValue(builder, value, 0, new HashSet<object>(ReferenceEqualityComparer.Instance));
            return builder.ToString().Replace("\r\n", "\n");
        }

        /// <summary>Records the innermost exception type, so wrapped (AutoMapper) and direct exceptions compare equal.</summary>
        public static string WriteException(Exception exception)
        {
            while (exception.InnerException is not null)
                exception = exception.InnerException;
            return $"<throws {exception.GetType().Name}>";
        }

        private static void WriteValue(StringBuilder builder, object? value, int depth, HashSet<object> path)
        {
            switch (value)
            {
                case null:
                    builder.Append("null");
                    return;
                case string s:
                    builder.Append('"').Append(s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r")).Append('"');
                    return;
                case bool b:
                    builder.Append(b ? "true" : "false");
                    return;
                case Enum e:
                    builder.Append(e.GetType().Name).Append('.').Append(e);
                    return;
                case DateTimeOffset dto:
                    builder.Append(IsNow(dto.UtcDateTime) ? "<now>" : dto.ToString("O", CultureInfo.InvariantCulture));
                    return;
                case DateTime dt:
                    builder.Append(IsNow(dt.Kind == DateTimeKind.Local ? dt.ToUniversalTime() : dt) ? "<now>" : dt.ToString("O", CultureInfo.InvariantCulture) + $" ({dt.Kind})");
                    return;
                // exact type: arrays of byte-based enums are also "byte[]" for the runtime and are written as lists
                case byte[] bytes when value.GetType() == typeof(byte[]):
                    builder.Append("bytes:").Append(Convert.ToBase64String(bytes));
                    return;
                case IFormattable formattable when value.GetType().IsPrimitive || value is decimal || value is Guid || value is TimeSpan || value is DateOnly:
                    builder.Append(formattable.ToString(null, CultureInfo.InvariantCulture));
                    return;
            }

            var type = value.GetType();
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
            {
                builder.Append('[');
                WriteValue(builder, type.GetProperty("Key")!.GetValue(value), depth + 1, path);
                builder.Append(" => ");
                WriteValue(builder, type.GetProperty("Value")!.GetValue(value), depth + 1, path);
                builder.Append(']');
                return;
            }

            if (depth >= MaxDepth)
            {
                builder.Append("<max depth>");
                return;
            }
            if (!type.IsValueType && !path.Add(value))
            {
                builder.Append("<cycle ").Append(type.Name).Append('>');
                return;
            }

            try
            {
                if (value is IDictionary dictionary)
                {
                    var entries = new List<(string Key, object? Value)>();
                    foreach (DictionaryEntry entry in dictionary)
                        entries.Add((Write(entry.Key), entry.Value));
                    // the concrete collection type is not compared: AutoMapper and Mapperly may choose different ones
                    builder.Append("dictionary {");
                    foreach (var (key, entryValue) in entries.OrderBy(e => e.Key, StringComparer.Ordinal))
                    {
                        NewLine(builder, depth + 1).Append(key).Append(": ");
                        WriteValue(builder, entryValue, depth + 1, path);
                    }
                    NewLine(builder, depth).Append('}');
                    return;
                }

                if (value is IEnumerable enumerable)
                {
                    builder.Append('[');
                    foreach (var element in enumerable)
                    {
                        NewLine(builder, depth + 1);
                        WriteValue(builder, element, depth + 1, path);
                    }
                    NewLine(builder, depth).Append(']');
                    return;
                }

                // entities nested below the first level are referenced data, not mapped output: simple values suffice
                var shallow = depth >= 2 && type.Namespace?.StartsWith("PAP.Domain", StringComparison.Ordinal) == true;
                builder.Append(TypeName(type)).Append(" {");
                foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                             .Where(p => p.GetIndexParameters().Length == 0 && p.GetMethod is not null)
                             .Where(p => !shallow || IsSimple(p.PropertyType))
                             .OrderBy(p => p.Name, StringComparer.Ordinal))
                {
                    NewLine(builder, depth + 1).Append(property.Name).Append(": ");
                    object? propertyValue;
                    try
                    {
                        propertyValue = property.GetValue(value);
                    }
                    catch (TargetInvocationException exception)
                    {
                        builder.Append(WriteException(exception));
                        continue;
                    }
                    if (propertyValue is not null && IsFrameworkService(propertyValue.GetType()))
                    {
                        builder.Append('<').Append(propertyValue.GetType().Name).Append('>');
                        continue;
                    }
                    WriteValue(builder, propertyValue, depth + 1, path);
                }
                NewLine(builder, depth).Append('}');
            }
            finally
            {
                if (!type.IsValueType)
                    path.Remove(value);
            }
        }

        private static bool IsFrameworkService(Type type)
            => type.Namespace is { } ns && (ns.StartsWith("Microsoft.", StringComparison.Ordinal) || ns.StartsWith("Castle.", StringComparison.Ordinal))
               && !typeof(IEnumerable).IsAssignableFrom(type);

        private static bool IsSimple(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            return type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal) || type == typeof(DateTimeOffset)
                   || type == typeof(DateTime) || type == typeof(DateOnly) || type == typeof(TimeSpan) || type == typeof(Guid);
        }

        private static bool IsNow(DateTime utc) => Math.Abs((utc - DateTime.UtcNow).TotalMinutes) < 30;

        private static string TypeName(Type type)
            => type.IsGenericType
                ? $"{type.Name[..type.Name.IndexOf('`')]}<{string.Join(", ", type.GetGenericArguments().Select(TypeName))}>"
                : type.IsDefined(typeof(CompilerGeneratedAttribute)) ? "anonymous" : type.Name;

        private static StringBuilder NewLine(StringBuilder builder, int depth) => builder.Append('\n').Append(' ', depth * 2);
    }
}
