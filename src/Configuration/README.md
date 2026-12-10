# Withywoods Configuration Library

[![Version](https://img.shields.io/nuget/v/Withywoods.Configuration.svg)](https://www.nuget.org/packages/Withywoods.Configuration/)
[![Downloads](https://img.shields.io/nuget/dt/Withywoods.Configuration.svg)](https://www.nuget.org/packages/Withywoods.Configuration/)

The `Withywoods.Configuration` package provides:

- `TryGetSection` and `TryGetSection<T>` IConfiguration extension methods

## Status

This package is no longer maintained, and 2.0.6 is its last version.
.NET provides the same check: `configuration.GetRequiredSection(key).Get<T>()`.
