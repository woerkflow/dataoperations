# Data Operations

A lightweight C# library providing pure operations on persistent data structures, following the principles of Data-Oriented Programming (DOP).

Data Operations separates data from behavior and provides a consistent API for creating, reading, updating and removing values in immutable maps.

## Features

- Separation of data and behavior
- Immutable map structures
- Pure data operations
- Nested path access
- Structural sharing
- Explicit error handling
- No dependency on Unity Engine
- Unit-tested public API

## Installation

The library is structured as a Unity package.

**Package name:** `com.woerkflow.dataoperations`

**Namespace:** `Woerkflow.Data`

**Assembly:** `Woerkflow.DataOperations`

Add the package to your Unity project and reference the `Woerkflow.DataOperations` assembly in your assembly definition.

### Dependencies

The library requires:

- `System.Collections.Immutable` (8.0.0)

The current Unity project manages this dependency and its required dependencies through NuGetForUnity.

## Quick Start

Import the namespace:

```csharp
using Woerkflow.Data;
```

### Creating Data

Create an immutable map from key-value pairs:

```csharp
var data = DataOperations.Map(
    ("name", "Explorer"),
    ("temperature", 20.0),
    ("active", true)
);
```

### Reading Data

Retrieve a value by its key:

```csharp
var name = DataOperations.Get<string>(
    data: data,
    key: "name"
);
```

### Reading Optional Data

Use `TryGet<T>` to retrieve an optional value without
throwing an exception when the key is absent:

```csharp
var found = DataOperations.TryGet<double>(
    data: data,
    key: "temperature",
    value: out var temperature
);
```

The operation returns `true` when the key exists and
the stored value is compatible with the requested type.

If the key does not exist, the operation returns `false`
and assigns `default(T)` to the output value.

An existing value with an incompatible type, including
a null value, throws an `InvalidCastException`.

Unlike combining `ContainsKey` and `Get<T>`, `TryGet<T>`
requires only one dictionary lookup.

`TryGet<T>` currently supports direct key access only.

### Updating Data

Add or replace a value without modifying the original map:

```csharp
var next = DataOperations.Set(
    data: data,
    value: 25.0,
    key: "temperature"
);
```

The original map remains unchanged.

### Removing Data

Remove an existing key-value pair:

```csharp
var next = DataOperations.Remove(
    data: data,
    key: "active"
);
```

## Nested Data

Maps can contain other immutable maps, allowing hierarchical data structures.

```csharp
var data = DataOperations.Map(
    ("name", "Explorer"),
    ("telemetry", DataOperations.Map(
        ("temperature", 20.0),
        ("voltage", 12.0)
    ))
);
```

Read a nested value:

```csharp
var temperature = DataOperations.Get<double>(
    data,
    "telemetry",
    "temperature"
);
```

Update a nested value:

```csharp
var next = DataOperations.Set(
    data,
    25.0,
    "telemetry",
    "temperature"
);
```

Remove a nested value:

```csharp
var next = DataOperations.Remove(
    data,
    "telemetry",
    "voltage"
);
```

Intermediate maps must already exist. Missing intermediate maps are not created automatically.

## API Overview

| Operation                | Description                      |
|---|---|
| `Map(fields)`            | Creates an immutable map. |
| `Get<T>(data, key)`      | Retrieves a value by key. |
| `Get<T>(data, path)`     | Retrieves a nested value. |
| `TryGet<T>(data, key, out value)` | Retrieves an optional value by key. |
| `Set(data, value, key)`  | Adds or replaces a value. |
| `Set(data, value, path)` | Adds or replaces a nested value. |
| `Remove(data, key)`      | Removes an existing entry. |
| `Remove(data, path)`     | Removes a nested entry. |

Detailed API contracts are provided through XML documentation comments.

## Immutability

All maps are represented as:

```csharp
ImmutableDictionary<string, object>
```

Data operations do not mutate existing maps. Instead, update and removal operations return the resulting map.

This allows multiple versions of the same data structure to coexist.

However, immutability is not enforced for stored objects. Callers are responsible for ensuring that stored values are immutable.

## Structural Sharing

Persistent data structures reuse unchanged parts of existing data structures.

When updating a nested value, only the affected path needs to be updated. Unchanged branches are shared between the original and resulting maps.

This avoids the need to perform a complete deep copy for every update.

An operation that does not change the data may return the original map instance.

## Bounded Execution

Data Operations uses iterative path traversal and
reconstruction instead of recursive path operations.

The library defines the following execution limits:

| Limit | Value |
|---|---:|
| MaxPathDepth | 32 |
| MaxFieldsPerMapCreation | 256 |

Operations exceeding these limits throw an
`ArgumentOutOfRangeException`.

Path updates use a bounded temporary array to retain
references to the maps along the affected path.
Original maps remain unchanged, and unaffected branches
are structurally shared.

These limits constrain individual library operations.
They do not impose a global limit on map size,
stored object size or total application memory usage.

Dynamic memory allocation remains permitted.

## Error Handling

The library uses exceptions to report invalid operations explicitly.

| Exception                   | Cause                                                      |
|---|---|
| `ArgumentNullException`     | A required map, value, fields array or path is null. |
| `ArgumentException`         | A key or path is invalid. |
| `KeyNotFoundException`      | A required key does not exist. |
| `InvalidCastException`      | A retrieved value is incompatible with the requested type. |
| `InvalidOperationException` | An intermediate value is not an immutable map. |
| `ArgumentOutOfRangeException` | An operation exceeds a defined execution limit. |

Additional behavior:

- Duplicate keys in `Map` use the last specified value.
- `Set` can add previously nonexistent keys.
- `Remove` requires the target key to exist.
- Empty intermediate maps are retained after removal.
- `Get<T>` does not perform automatic type conversion.
- `TryGet<T>` returns `false` only when the requested key does not exist.
- `TryGet<T>` assigns `default(T)` to the output value when the key is missing.
- Existing null values and incompatible value types are rejected.
- Neither `Get<T>` nor `TryGet<T>` performs automatic type conversion.

## Design Principles

The library follows the four principles of Data-Oriented Programming described by Yehonathan Sharvit:

1. Separate code from data.
2. Represent data with generic data structures.
3. Treat data as immutable.
4. Separate data schema from data representation.

Data Operations provides generic data manipulation primitives. Domain-specific behavior, validation and schemas remain the responsibility of the consuming application.

## Scope and Limitations

Data Operations deliberately focuses on a small set of generic map operations.

The library does not provide:

- Deep immutability enforcement
- Schema validation
- Automatic type conversion
- Automatic creation of intermediate maps
- Serialization
- Domain-specific behavior

It is not an Entity Component System (ECS) or a data-oriented performance framework.

## Testing

The package includes NUnit tests covering:

- Map creation
- Key-based operations
- Path-based operations
- Input validation
- Exception behavior
- Preservation of original data
- Structural sharing

Tests can be executed using the Unity Test Runner once the test assembly is configured.

## References

- Yehonathan Sharvit — *Data-Oriented Programming: Reduce Software Complexity*
- Microsoft — `System.Collections.Immutable`

## Author

woerkflow - Florian Liebetrau