# Withywoods ASP.NET Core MVC Testing Library

[![Version](https://img.shields.io/nuget/v/Withywoods.AspNetCore.Mvc.Testing.svg)](https://www.nuget.org/packages/Withywoods.AspNetCore.Mvc.Testing/)
[![Downloads](https://img.shields.io/nuget/dt/Withywoods.AspNetCore.Mvc.Testing.svg)](https://www.nuget.org/packages/Withywoods.AspNetCore.Mvc.Testing/)

The `Withywoods.AspNetCore.Mvc.Testing` package provides:

- `KestrelWebAppFactory` class

## Status

This package is no longer maintained, and 2.0.6 is its last version.
Since .NET 10, `WebApplicationFactory` starts Kestrel with `UseKestrel()` and `StartServer()`,
and the few lines that read the server address can live in the test project.
