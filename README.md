# Data Operations

A lightweight C# library providing pure operations on persistent
data structures, following the principles of Data-Oriented
Programming (DOP).

Data Operations separates data from behavior and provides
a consistent API for creating, reading, updating and removing
values in immutable maps.

## Features

- Immutable data structures
- Pure data operations
- Nested path access
- Structural sharing
- Explicit error handling
- Iterative path traversal
- No Unity Engine dependencies
- No application-specific dependencies
- XML API documentation
- NUnit unit and architecture tests

## Installation

Data Operations is distributed as a Unity package through GitHub.

### Requirements

- Unity 6.7 development baseline
- System.Collections.Immutable 8.0.0
- Git

The runtime library does not depend on Unity Engine.
Support for earlier Unity versions has not been verified.

### Dependencies

The following NuGet packages must be available in the
consuming Unity project:

| Package | Version |
|---|---|
| System.Collections.Immutable | 8.0.0 |
| System.Runtime.CompilerServices.Unsafe | 6.0.0 |

The recommended way to manage these dependencies is
[NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity).

Install System.Collections.Immutable through NuGetForUnity
and allow it to resolve the required transitive dependencies.

These dependencies must be provided by the consuming project.
They are not bundled with Data Operations.

### Unity Package Manager

The versioned URL below is available once the corresponding
release tag has been published.

1. Open the Unity Package Manager.
2. Select the option to install a package from a Git URL.
3. Enter the following URL:

```text
https://github.com/woerkflow/dataoperations.git#v0.3.0
```

Alternatively, add the following entry to the dependencies
object in your project's `Packages/manifest.json`:

```json
"com.woerkflow.dataoperations": "https://github.com/woerkflow/dataoperations.git#v0.3.0"
```

### Assembly Reference

Reference the following assembly in your application's
assembly definition:

```text
Woerkflow.DataOperations
```

Import the namespace:

```csharp
using Woerkflow.Data;
```

## Quick Start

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

Retrieve an optional value without throwing an exception
when the key does not exist:

```csharp
var found = DataOperations.TryGet<double>(
    data: data,
    key: "temperature",
    value: out var temperature
);
```

`TryGet<T>` returns `false` if the key does not exist.

An existing value with an incompatible type, including
a null value, throws an `InvalidCastException`.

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

Maps can contain other immutable maps, representing
hierarchical data structures.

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

Intermediate maps must already exist.
Missing intermediate maps are not created automatically.

## API Reference

| Operation | Description |
|---|---|
| `Map(fields)` | Creates an immutable map. |
| `Get<T>(data, key)` | Retrieves a value by key. |
| `Get<T>(data, path)` | Retrieves a nested value. |
| `TryGet<T>(data, key, out value)` | Retrieves an optional value. |
| `Set(data, value, key)` | Adds or replaces a value. |
| `Set(data, value, path)` | Adds or replaces a nested value. |
| `Remove(data, key)` | Removes an existing entry. |
| `Remove(data, path)` | Removes a nested entry. |

Detailed API contracts are available through XML
documentation comments in the source code.

## Design Principles

Data Operations follows the four principles of
Data-Oriented Programming described by Yehonathan Sharvit:

1. Separate code from data.
2. Represent data with generic data structures.
3. Treat data as immutable.
4. Separate data schema from data representation.

Domain-specific behavior, validation and schemas remain
the responsibility of the consuming application.

## Immutability

All maps are represented as:

```csharp
ImmutableDictionary<string, object>
```

Operations do not mutate existing maps.
Updates and removals return the resulting map.

Deep immutability is not enforced.

Callers are responsible for ensuring that stored objects
are immutable.

## Structural Sharing

Persistent data structures reuse unchanged parts of
existing data structures.

When updating nested data, only the affected path needs
to be reconstructed. Unchanged branches are shared between
the original and resulting maps.

An operation that does not change the data may return
the original map instance.

## Resource Usage

Path traversal and reconstruction are implemented iteratively
rather than recursively.

The library does not enforce a fixed maximum path depth
or number of fields per map creation. Nested updates and
removals allocate a temporary array whose size is proportional
to the path length.

Resource usage depends on the supplied data and operation.
Applications are responsible for enforcing any domain-specific
limits, especially when processing untrusted input.

## Error Handling

Invalid operations are reported explicitly through exceptions.

| Exception | Cause |
|---|---|
| `ArgumentNullException` | A required argument is null. |
| `ArgumentException` | An invalid key or path was provided. |
| `KeyNotFoundException` | A required key does not exist. |
| `InvalidCastException` | A value is incompatible with the requested type. |
| `InvalidOperationException` | An intermediate value is not an immutable map. |

Additional behavior:

- Duplicate keys in `Map` use the last specified value.
- Null values are rejected during map creation and updates.
- `Set` can add previously nonexistent keys.
- `Remove` requires the target key to exist.
- Empty intermediate maps are retained after removal.
- Automatic type conversion is not performed.
- `TryGet<T>` returns false only when a key is missing.
- `TryGet<T>` supports direct key access only.

## Scope and Limitations

Data Operations deliberately focuses on generic map operations.

It does not provide:

- Deep immutability enforcement
- Schema validation
- Automatic type conversion
- Automatic creation of intermediate maps
- Serialization
- Domain-specific behavior

Data Operations is not an Entity Component System (ECS)
or a data-oriented performance framework.

## Package Structure

```text
Runtime/
    DataOperations.cs
    Woerkflow.DataOperations.asmdef

Tests/
    Editor/
        ArchitectureTests.cs
        DataOperationsTests.cs
        Woerkflow.DataOperations.Tests.asmdef

CHANGELOG.md
LICENSE
README.md
package.json
```

## Testing

The package includes NUnit tests covering the public API,
input validation, exception behavior, structural sharing
and assembly dependencies.

To run the tests:

1. Ensure Unity Test Framework is installed.
2. Add the package name to the `testables` array in
   your project's `Packages/manifest.json`.

```json
"testables": [
  "com.woerkflow.dataoperations"
]
```

3. Open the Unity Test Runner.
4. Select Edit Mode and run the tests.

## Versioning

This project follows [Semantic Versioning](https://semver.org/).

Version 0.x releases are considered initial development.
The public API may change before version 1.0.0.

See the [Changelog](CHANGELOG.md) for version history.

## Contributing

Bug reports, feature requests and contributions are welcome.

Please use the GitHub issue tracker to report problems
or propose changes.

## References

- Yehonathan Sharvit —
  Data-Oriented Programming: Reduce Software Complexity
- [System.Collections.Immutable](https://www.nuget.org/packages/System.Collections.Immutable/8.0.0)
- [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity)

## License

This project is licensed under the MIT License.

See the [LICENSE](LICENSE) file for details.

## Author

Florian Liebetrau — woerkflow