using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.Contracts;

namespace  Woerkflow.Data
{
    /// <summary>
    /// Provides pure operations for creating, reading,
    /// updating and removing values in persistent maps.
    /// </summary>
    /// <remarks>
    /// Operations do not mutate the supplied maps.
    /// Unchanged branches are structurally shared.
    ///
    /// Immutability is not enforced for stored values.
    /// Callers are responsible for using immutable values.
    /// </remarks>
    public static class DataOperations
    {
        /// <summary>
        /// Maximum number of keys accepted by a path operation.
        /// </summary>
        public const int MaxPathDepth = 32;

        /// <summary>
        /// Maximum number of field entries accepted by a single
        /// map creation operation.
        /// </summary>
        public const int MaxFieldsPerMapCreation = 256;

        /// <summary>
        /// Creates an immutable map from the specified key-value pairs.
        /// </summary>
        /// <param name="fields">
        /// The key-value pairs to include in the map.
        /// If a key occurs multiple times, the last value is used.
        /// </param>
        /// <returns>
        /// An immutable map containing the specified fields.
        /// Returns an empty map if no fields are provided.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Fields or any field value is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// A field key is null, empty or whitespace.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The number of fields exceeds MaxFieldsPerMapCreation.
        /// </exception>
        [Pure]
        public static ImmutableDictionary<string, object> Map(
            params (string Key, object Value)[] fields
        ) {
            if (fields == null)
            {
                throw new ArgumentNullException(nameof(fields));
            }

            if (fields.Length == 0)
            {
                return ImmutableDictionary<string, object>.Empty;
            }

            if (fields.Length > MaxFieldsPerMapCreation)
            {
                throw new ArgumentOutOfRangeException(
                    paramName: nameof(fields),
                    message: $"Maximum field count of {MaxFieldsPerMapCreation} exceeded."
                );
            }

            var builder = ImmutableDictionary.CreateBuilder<string, object>();

            for (var i = 0; i < fields.Length; i++)
            {
                var field = fields[i];

                if (string.IsNullOrWhiteSpace(field.Key))
                {
                    throw new ArgumentException(
                        message: $"Field key at index {i} must not be null or whitespace.",
                        paramName: nameof(fields)
                    );
                }

                builder[field.Key] = field.Value ?? throw new ArgumentNullException(
                    paramName: nameof(fields),
                    message: $"Value for key '{field.Key}' must not be null."
                );
            }

            return builder.ToImmutable();
        }

        /// <summary>
        /// Retrieves a value of the specified type from the map.
        /// </summary>
        /// <typeparam name="T">
        /// The expected type of the stored value.
        /// </typeparam>
        /// <param name="data">The map to read from.</param>
        /// <param name="key">The key identifying the value.</param>
        /// <returns>
        /// The value associated with the specified key.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Data is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The key is null, empty or whitespace.
        /// </exception>
        /// <exception cref="KeyNotFoundException">
        /// The specified key does not exist.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The stored value is not compatible with the specified type.
        /// </exception>
        [Pure]
        public static T Get<T>(
            ImmutableDictionary<string, object> data,
            string key
        ) => TryGet<T>(
            data: data,
            key: key,
            value: out var value
        ) ? value : throw new KeyNotFoundException($"Key '{key}' does not exist.");

        /// <summary>
        /// Retrieves a value of the specified type at a nested path.
        /// </summary>
        /// <typeparam name="T">
        /// The expected type of the stored value.
        /// </typeparam>
        /// <param name="data">The root map to read from.</param>
        /// <param name="path">
        /// The sequence of keys identifying the target value.
        /// Intermediate values must be immutable maps.
        /// </param>
        /// <returns>
        /// The value located at the specified path.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Data or path is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The path is empty or contains an invalid key.
        /// </exception>
        /// <exception cref="KeyNotFoundException">
        /// A key along the specified path does not exist.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// An intermediate value is not an immutable map.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The stored value is not compatible with the specified type.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The path length exceeds MaxPathDepth.
        /// </exception>
        [Pure]
        public static T Get<T>(
            ImmutableDictionary<string, object> data,
            params string[] path
        ) {
            ValidateMapDataPath(
                data: data,
                path: path
            );

            object current = data;

            for (var i = 0; i < path.Length; i++)
            {
                var key = path[i];

                if (current is not ImmutableDictionary<string, object> map)
                {
                    throw new InvalidOperationException($"Cannot traverse '{key}'. Current value is not a map.");
                }

                if (!map.TryGetValue(
                        key: key,
                        value: out current
                    )
                ) {
                    throw new KeyNotFoundException($"Key '{key}' does not exist.");
                }
            }

            return current is not T result
                ? throw new InvalidCastException($"Value at path is not of type {typeof(T).Name}.")
                : result;
        }

        /// <summary>
        /// Attempts to retrieve a value of the specified type
        /// from the map.
        /// </summary>
        /// <typeparam name="T">
        /// The expected type of the stored value.
        /// </typeparam>
        /// <param name="data">
        /// The map to read from.
        /// </param>
        /// <param name="key">
        /// The key identifying the value.
        /// </param>
        /// <param name="value">
        /// The retrieved value if the key exists;
        /// otherwise, <c>default(T)</c>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the key exists and its value
        /// is compatible with the specified type;
        /// <see langword="false"/> if the key does not exist.
        /// </returns>
        /// <remarks>
        /// A missing key is not considered an error.
        /// Existing values with an incompatible type, including
        /// null values, are rejected.
        /// No automatic type conversion is performed.
        /// The supplied map is not modified.
        /// </remarks>
        /// <exception cref="ArgumentNullException">
        /// Data is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The key is null, empty or whitespace.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The stored value is null or is not compatible
        /// with the specified type.
        /// </exception>
        [Pure]
        public static bool TryGet<T>(
            ImmutableDictionary<string, object> data,
            string key,
            out T value
        ) {
            ValidateMapDataKey(
                data: data,
                key: key
            );

            if (!data.TryGetValue(
                    key: key,
                    value: out var raw
                )
            ) {
                value = default;
                return false;
            }

            value = raw is T typedValue
                ? typedValue
                : throw new InvalidCastException(
                    $"Value at '{key}' is not of type {typeof(T).Name}."
                );

            return true;
        }

        /// <summary>
        /// Adds or replaces a value without modifying the original map.
        /// </summary>
        /// <param name="data">The original map.</param>
        /// <param name="value">The value to store.</param>
        /// <param name="key">
        /// The key identifying the target location.
        /// The key does not need to exist.
        /// </param>
        /// <returns>
        /// The resulting immutable map.
        /// Unchanged data is structurally shared.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Data or value is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The key is null, empty or whitespace.
        /// </exception>
        [Pure]
        public static ImmutableDictionary<string, object> Set(
            ImmutableDictionary<string, object> data,
            object value,
            string key
        ) {
            ValidateMapDataKeyValue(
                data: data,
                key: key,
                value: value
            );

            return data.SetItem(
                key: key,
                value: value
            );
        }

        /// <summary>
        /// Sets a value at the specified path without
        /// modifying the original map.
        /// </summary>
        /// <param name="data">The original map.</param>
        /// <param name="value">The value to store.</param>
        /// <param name="path">
        /// The sequence of keys identifying the target location.
        /// Intermediate maps must already exist.
        /// </param>
        /// <returns>
        /// The resulting immutable map.
        /// Unchanged branches are structurally shared.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Data, value or path is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The path is empty or contains an invalid key.
        /// </exception>
        /// <exception cref="KeyNotFoundException">
        /// An intermediate key does not exist.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// An intermediate value is not an immutable map.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The path length exceeds MaxPathDepth.
        /// </exception>
        [Pure]
        public static ImmutableDictionary<string, object> Set(
            ImmutableDictionary<string, object> data,
            object value,
            params string[] path
        ) {
            ValidateMapDataPathValue(
                data: data,
                value: value,
                path: path
            );

            if (path.Length == 1)
            {
                return data.SetItem(
                    key: path[0],
                    value: value
                );
            }

            var maps = TraversePath(
                data: data,
                path: path
            );

            var leaf = maps[path.Length - 1];

            var updatedLeaf = leaf.SetItem(
                key: path[^1],
                value: value
            );

            return RebuildPath(
                maps: maps,
                path: path,
                updatedLeaf: updatedLeaf
            );
        }

        /// <summary>
        /// Removes a key-value pair without modifying the original map.
        /// </summary>
        /// <param name="data">The original map.</param>
        /// <param name="key">
        /// The key identifying the entry to remove.
        /// </param>
        /// <returns>
        /// The resulting immutable map without the specified entry.
        /// Unchanged data is structurally shared.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Data is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The key is null, empty or whitespace.
        /// </exception>
        /// <exception cref="KeyNotFoundException">
        /// The specified key does not exist.
        /// </exception>
        [Pure]
        public static ImmutableDictionary<string, object> Remove(
            ImmutableDictionary<string, object> data,
            string key
        ) {
            ValidateMapDataKey(
                data: data,
                key: key
            );

            return !data.ContainsKey(key)
                ? throw new KeyNotFoundException($"Key '{key}' does not exist.")
                : data.Remove(key);
        }

        /// <summary>
        /// Removes a key-value pair at a nested path without
        /// modifying the original map.
        /// </summary>
        /// <param name="data">The original root map.</param>
        /// <param name="path">
        /// The sequence of keys identifying the entry to remove.
        /// Intermediate values must be immutable maps.
        /// </param>
        /// <returns>
        /// The resulting immutable map without the specified entry.
        /// Unchanged branches are structurally shared.
        /// </returns>
        /// <remarks>
        /// Empty intermediate maps are retained.
        /// </remarks>
        /// <exception cref="ArgumentNullException">
        /// Data or path is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The path is empty or contains an invalid key.
        /// </exception>
        /// <exception cref="KeyNotFoundException">
        /// A key along the specified path does not exist.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// An intermediate value is not an immutable map.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The path length exceeds MaxPathDepth.
        /// </exception>
        [Pure]
        public static ImmutableDictionary<string, object> Remove(
            ImmutableDictionary<string, object> data,
            params string[] path
        ) {
            ValidateMapDataPath(
                data: data,
                path: path
            );

            if (path.Length == 1)
            {
                return Remove(
                    data: data,
                    key: path[0]
                );
            }

            var maps = TraversePath(
                data: data,
                path: path
            );

            var leaf = maps[path.Length - 1];

            var updatedLeaf = Remove(
                data: leaf,
                key: path[^1]
            );

            return RebuildPath(
                maps: maps,
                path: path,
                updatedLeaf: updatedLeaf
            );
        }

        // ---------------------------
        // Helper
        // ---------------------------

        [Pure]
        private static ImmutableDictionary<string, object>[] TraversePath(
            ImmutableDictionary<string, object> data,
            string[] path
        ) {
            var maps = new ImmutableDictionary<string, object>[path.Length];

            maps[0] = data;

            for (var i = 0; i < path.Length - 1; i++)
            {
                var key = path[i];

                if (!maps[i].TryGetValue(
                        key: key,
                        value: out var childValue
                    )
                ) {
                    throw new KeyNotFoundException($"Key '{key}' does not exist.");
                }

                if (childValue is not ImmutableDictionary<string, object> child)
                {
                    throw new InvalidOperationException($"Cannot traverse '{key}'. Value is not a map.");
                }

                maps[i + 1] = child;
            }

            return maps;
        }

        [Pure]
        private static ImmutableDictionary<string, object> RebuildPath(
            ImmutableDictionary<string, object>[] maps,
            string[] path,
            ImmutableDictionary<string, object> updatedLeaf
        ) {
            var candidate = updatedLeaf;

            for (var i = path.Length - 2; i >= 0; i--)
            {
                candidate = maps[i].SetItem(
                    key: path[i],
                    value: candidate
                );
            }

            return candidate;
        }

        // ---------------------------
        // Validation
        // ---------------------------

        private static void ValidateMapData(
            ImmutableDictionary<string, object> data
        ) {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }
        }

        private static void ValidateMapDataKey(
            ImmutableDictionary<string, object> data,
            string key
        ) {
            ValidateMapData(data);

            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException(
                    message: "Key must not be null or whitespace.",
                    paramName: nameof(key)
                );
            }
        }

        private static void ValidateMapDataKeyValue(
            ImmutableDictionary<string, object> data,
            string key,
            object value
        ) {
            ValidateMapDataKey(
                data: data,
                key: key
            );

            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }
        }

        private static void ValidateMapDataPath(
            ImmutableDictionary<string, object> data,
            params string[] path
        ) {
            ValidateMapData(
                data: data
            );

            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            if (path.Length == 0)
            {
                throw new ArgumentException(
                    message: "Path must not be empty.",
                    paramName: nameof(path)
                );
            }

            if (path.Length > MaxPathDepth)
            {
                throw new ArgumentOutOfRangeException(
                    paramName: nameof(path),
                    message: $"Maximum path depth of {MaxPathDepth} exceeded."
                );
            }

            for (var i = 0; i < path.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(path[i]))
                {
                    throw new ArgumentException(
                        message: $"Path key at index {i} must not be null or whitespace.",
                        paramName: nameof(path)
                    );
                }
            }
        }

        private static void ValidateMapDataPathValue(
            ImmutableDictionary<string, object> data,
            object value,
            params string[] path
        ) {
            ValidateMapDataPath(
                data: data,
                path: path
            );

            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }
        }
    }
}
