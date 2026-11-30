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
using System.Reflection;
using System.Runtime.CompilerServices;

namespace PAP.Web.Test.Mapping
{
    /// <summary>How an object graph is populated for a mapping snapshot.</summary>
    public enum FillMode
    {
        /// <summary>Every writable property is set; collections get two elements.</summary>
        Full,

        /// <summary>Reference properties stay null and collections stay empty; value types get values.</summary>
        Sparse
    }

    /// <summary>
    /// Creates deterministic object graphs for mapping snapshot tests. The same type, mode and seed always produce the
    /// same values, so the output of two mapper implementations can be compared.
    /// </summary>
    public static class ObjectFiller
    {
        private const int MaxDepth = 3;
        private static readonly DateTimeOffset BaseDate = new(2026, 3, 1, 9, 30, 0, TimeSpan.Zero);

        public static T Create<T>(FillMode mode, int seed) => (T)Create(typeof(T), mode, seed);

        /// <summary>Object with simple values only (no navigations), e.g. an existing entity that a form is mapped onto.</summary>
        public static T CreateShallow<T>(int seed) => (T)CreateObject(typeof(T), FillMode.Full, seed, MaxDepth);

        public static object Create(Type type, FillMode mode, int seed)
            => CreateValue(type, "root", mode, seed, 0) ?? throw new InvalidOperationException($"Cannot create {type}");

        private static object? CreateValue(Type type, string name, FillMode mode, int seed, int depth)
        {
            var nullable = Nullable.GetUnderlyingType(type);
            if (nullable is not null)
                return CreateValue(nullable, name, mode, seed, depth);

            if (type == typeof(string))
                return mode == FillMode.Sparse && depth > 0 ? null : $"{name}_{seed}";
            if (type == typeof(bool))
                return (Hash(name) + seed) % 2 == 0;
            if (type == typeof(int) || type == typeof(long) || type == typeof(short) || type == typeof(byte)
                || type == typeof(uint) || type == typeof(ulong) || type == typeof(ushort) || type == typeof(sbyte))
                return Convert.ChangeType(1 + (Hash(name) + seed) % 90, type);
            if (type == typeof(decimal) || type == typeof(double) || type == typeof(float))
                return Convert.ChangeType(1.5 + (Hash(name) + seed) % 90, type);
            if (type == typeof(DateTimeOffset))
                return BaseDate.AddDays(seed).AddMinutes(Hash(name) % 600);
            if (type == typeof(DateTime))
                return BaseDate.UtcDateTime.AddDays(seed).AddMinutes(Hash(name) % 600);
            if (type == typeof(DateOnly))
                return DateOnly.FromDateTime(BaseDate.UtcDateTime.AddDays(seed + Hash(name) % 30));
            if (type == typeof(TimeSpan))
                return TimeSpan.FromMinutes(1 + (Hash(name) + seed) % 600);
            if (type == typeof(Guid))
                return new Guid(Hash(name) + seed, 0, 0, new byte[8]);
            if (type == typeof(byte[]))
                return mode == FillMode.Sparse ? null : new byte[] { (byte)seed, 1, 2 };
            if (type.IsEnum)
            {
                var values = Enum.GetValues(type);
                return values.Length == 0 ? Activator.CreateInstance(type) : values.GetValue((Hash(name) + seed) % values.Length);
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
            {
                var args = type.GetGenericArguments();
                return Activator.CreateInstance(type,
                    CreateValue(args[0], name + "Key", FillMode.Full, seed, depth + 1),
                    CreateValue(args[1], name + "Value", mode, seed, depth + 1));
            }

            if (IsDictionary(type, out var keyType, out var valueType))
            {
                var dictionary = (IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(keyType!, valueType!))!;
                if (mode == FillMode.Full && depth < MaxDepth)
                {
                    for (var i = 1; i <= 2; i++)
                    {
                        var key = CreateValue(keyType!, $"{name}Key{i}", FillMode.Full, seed, depth + 1);
                        if (key is not null && !dictionary.Contains(key))
                            dictionary[key] = CreateValue(valueType!, $"{name}Value{i}", mode, seed, depth + 1);
                    }
                }
                return dictionary;
            }

            if (IsCollection(type, out var elementType))
                return CreateCollection(type, elementType!, name, mode, seed, depth);

            if (type.IsInterface || type.IsAbstract || type.Namespace?.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal) == true)
                return null;

            if (depth > 0 && mode == FillMode.Sparse)
                return null;
            if (depth > MaxDepth)
                return null;

            return CreateObject(type, mode, seed, depth);
        }

        /// <summary>Objects at <see cref="MaxDepth"/> are leaves: simple values are set, navigations are not.</summary>
        private static object CreateObject(Type type, FillMode mode, int seed, int depth)
        {
            var leaf = depth >= MaxDepth;
            var instance = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes) is not null
                ? Activator.CreateInstance(type, nonPublic: true)!
                : RuntimeHelpers.GetUninitializedObject(type);

            foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public).OrderBy(p => p.Name, StringComparer.Ordinal))
            {
                if (property.GetIndexParameters().Length > 0 || property.SetMethod is null || !property.SetMethod.IsPublic)
                    continue;
                if (leaf && !IsSimple(property.PropertyType))
                    continue;

                var value = CreateValue(property.PropertyType, property.Name, mode, seed, depth + 1);
                if (value is null && property.PropertyType.IsValueType && Nullable.GetUnderlyingType(property.PropertyType) is null)
                    continue;

                try
                {
                    property.SetValue(instance, value);
                }
                catch (TargetInvocationException)
                {
                    // properties with validating setters keep their default value
                }
            }

            return instance;
        }

        private static object CreateCollection(Type type, Type elementType, string name, FillMode mode, int seed, int depth)
        {
            var listType = typeof(List<>).MakeGenericType(elementType);
            var list = (IList)Activator.CreateInstance(listType)!;
            if (mode == FillMode.Full && depth < MaxDepth)
            {
                for (var i = 1; i <= 2; i++)
                {
                    // elements stay on the level of the collection, so navigations of list items are populated as well
                    var element = CreateValue(elementType, $"{name}{i}", mode, seed * 10 + i, depth);
                    if (element is not null)
                        list.Add(element);
                }
            }

            if (type.IsArray)
            {
                var array = Array.CreateInstance(elementType, list.Count);
                list.CopyTo(array, 0);
                return array;
            }
            if (type.IsAssignableFrom(listType))
                return list;
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(HashSet<>))
                return Activator.CreateInstance(type, list)!;

            var target = Activator.CreateInstance(type)!;
            var add = type.GetMethod("Add", [elementType]);
            foreach (var element in list)
                add?.Invoke(target, [element]);
            return target;
        }

        private static bool IsDictionary(Type type, out Type? keyType, out Type? valueType)
        {
            keyType = valueType = null;
            var dictionary = type.IsGenericType && type.GetGenericTypeDefinition() is var definition
                && (definition == typeof(Dictionary<,>) || definition == typeof(IDictionary<,>) || definition == typeof(IReadOnlyDictionary<,>))
                ? type
                : null;
            if (dictionary is null)
                return false;
            var args = dictionary.GetGenericArguments();
            keyType = args[0];
            valueType = args[1];
            return true;
        }

        private static bool IsCollection(Type type, out Type? elementType)
        {
            elementType = null;
            if (type == typeof(string))
                return false;
            if (type.IsArray)
            {
                elementType = type.GetElementType();
                return true;
            }
            var enumerable = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                ? type
                : type.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
            if (enumerable is null)
                return false;
            elementType = enumerable.GetGenericArguments()[0];
            return true;
        }

        private static bool IsSimple(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            return type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal) || type == typeof(DateTimeOffset)
                   || type == typeof(DateTime) || type == typeof(DateOnly) || type == typeof(TimeSpan) || type == typeof(Guid) || type == typeof(byte[]);
        }

        private static int Hash(string name)
        {
            unchecked
            {
                var hash = 17;
                foreach (var c in name)
                    hash = hash * 31 + c;
                return Math.Abs(hash % 100_000);
            }
        }
    }
}
