# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [0.3.0]

### Changed

- Map creation and path operations no longer enforce fixed input-size limits.
- Applications are responsible for domain-specific resource limits.
- Added regression coverage for large maps and deep paths.

### Removed

- Public constants `MaxPathDepth` and `MaxFieldsPerMapCreation`.
- `ArgumentOutOfRangeException` for exceeding the former limits.

## [0.2.0]

Initial public release of Data Operations.

### Added

- Immutable map creation using `Map`.
- Typed value retrieval using `Get<T>`.
- Optional value retrieval using `TryGet<T>`.
- Immutable value updates using `Set`.
- Immutable value removal using `Remove`.
- Nested path support for `Get`, `Set` and `Remove`.
- Structural sharing for immutable data updates.
- Explicit input validation and exception handling.
- Iterative path traversal and reconstruction.
- Configured limits for path depth and map creation.
- XML documentation for the public API.
- NUnit unit tests.
- Architecture tests to verify assembly independence.
- Unity Package Manager support.
- MIT license.
- Package documentation.