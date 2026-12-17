# BB84.Eventing

[![CI](https://github.com/BoBoBaSs84/BB84.Eventing/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BoBoBaSs84/BB84.Eventing/actions/workflows/ci.yml)
[![CD](https://github.com/BoBoBaSs84/BB84.Eventing/actions/workflows/cd.yml/badge.svg?branch=main)](https://github.com/BoBoBaSs84/BB84.Eventing/actions/workflows/cd.yml)
[![CodeQL](https://github.com/BoBoBaSs84/BB84.Eventing/actions/workflows/github-code-scanning/codeql/badge.svg?branch=main)](https://github.com/BoBoBaSs84/BB84.Eventing/actions/workflows/github-code-scanning/codeql)
[![Dependabot](https://github.com/BoBoBaSs84/BB84.Eventing/actions/workflows/dependabot/dependabot-updates/badge.svg?branch=main)](https://github.com/BoBoBaSs84/BB84.Eventing/actions/workflows/dependabot/dependabot-updates)

[![.NET](https://img.shields.io/badge/net10.0-5C2D91?logo=.NET&labelColor=gray)](https://github.com/BoBoBaSs84/BB84.Eventing)
[![C#](https://img.shields.io/badge/C%23-14.0-239120)](https://github.com/BoBoBaSs84/BB84.Eventing)
[![Issues](https://img.shields.io/github/issues/BoBoBaSs84/BB84.Eventing)](https://github.com/BoBoBaSs84/BB84.Eventing/issues)
[![Commit](https://img.shields.io/github/last-commit/BoBoBaSs84/BB84.Eventing)](https://github.com/BoBoBaSs84/BB84.Eventing/commit/main)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/BoBoBaSs84/BB84.Eventing/blob/main/LICENSE)
[![RepoSize](https://img.shields.io/github/repo-size/BoBoBaSs84/BB84.Eventing)](https://github.com/BoBoBaSs84/BB84.Eventing)
[![Release](https://img.shields.io/github/v/release/BoBoBaSs84/BB84.Eventing)](https://github.com/BoBoBaSs84/BB84.Eventing/releases/latest)

A small, thread-safe, in-process publish/subscribe library for .NET.

- Strongly typed events with an auto-generated `Id` and a UTC `OccurredAt` timestamp.
- Synchronous and asynchronous handlers.
- Subscriptions are `IDisposable`: dispose to unsubscribe.
- Lock-free publishing over copy-on-write handler snapshots.

## Requirements

- .NET 10 SDK. `global.json` pins `10.0.405` and rolls forward to the latest feature band.
- The project targets `net10.0`; the solution uses the `.slnx` format.

## Installation

Install the NuGet package:

```pwsh
dotnet add package BB84.Eventing
```

Or reference the project directly:

```pwsh
dotnet add <your-project> reference src/BB84.Eventing/BB84.Eventing.csproj
```

## Getting started

### Define an event

Derive from `Event`, or implement `IEvent` yourself:

```csharp
public sealed class OrderPlaced(int orderId) : Event
{
    public int OrderId { get; } = orderId;
}
```

### Subscribe and publish

```csharp
IEventService events = new EventService();

using IDisposable subscription = events.Subscribe<OrderPlaced>(e =>
    Console.WriteLine($"Order {e.OrderId} placed at {e.OccurredAt:O}"));

events.Publish(new OrderPlaced(42));
```

### Async handlers

```csharp
using IDisposable subscription = events.SubscribeAsync<OrderPlaced>(async (e, ct) =>
    await SendConfirmationAsync(e.OrderId, ct));

await events.PublishAsync(new OrderPlaced(42), cancellationToken);
```

### Dependency injection

`EventService` has no dependencies. Register one shared instance:

```csharp
services.AddSingleton<IEventService, EventService>();
```

## Behavior

| Topic | Behavior |
|-------|----------|
| Handler matching | Handlers are selected by the **runtime type** of the message, not the generic argument. An `OrderPlaced` published as `IEvent` still reaches `OrderPlaced` handlers. |
| Inheritance | No fan-out to base types or interfaces. Only the exact runtime type matches. |
| Abstract types | Subscribing to an interface or abstract type throws `ArgumentException`. |
| `Publish` | Runs synchronous handlers only, in subscription order. If one throws, the remaining handlers are not invoked. |
| `PublishAsync` | Runs synchronous handlers first, then all asynchronous handlers concurrently. If a synchronous handler throws, no asynchronous handler runs and the returned task faults. A failing async handler does not stop the others; the returned task faults after all have finished. Awaiting it rethrows the first exception; inspect `Task.Exception` for all of them. |
| Cancellation | `PublishAsync` throws if the token is already cancelled, and passes the token to every async handler. |
| Unsubscribe | Dispose the returned subscription. Disposing more than once is safe. A publish already in progress may still invoke the handler once after disposal. |
| Thread safety | Subscribing, unsubscribing and publishing are safe from multiple threads. |
| Null arguments | A `null` handler or message throws `ArgumentNullException`. |

## Building and testing

```pwsh
dotnet build BB84.Eventing.slnx
dotnet test BB84.Eventing.slnx
```

Tests use `MSTest.Sdk` and run in parallel at method level, on Microsoft.Testing.Platform. Both are pinned in `global.json`.

Pack the library:

```pwsh
dotnet pack src/BB84.Eventing/BB84.Eventing.csproj -c Release
```

## Repository layout

```
src/BB84.Eventing/          Library: IEvent, Event, IEventService, EventService
tests/BB84.Eventing.Tests/  MSTest unit tests
.github/workflows/          CI (build, test, pack) and CD (release, NuGet publish)
Directory.Build.props       Versioning, analyzers, package metadata
global.json                 SDK, MSTest.Sdk and test runner pins
```

## Releasing

Push a tag of the form `v<major>.<minor>.<patch>.<revision>`, for example `v1.0.26351.600`. The CD workflow builds and tests the solution, creates a GitHub release and publishes the package to NuGet.org.

## Contributing

Issues and pull requests are welcome. Please follow the [Code of Conduct](https://github.com/BoBoBaSs84/BB84.Eventing/blob/main/CODE_OF_CONDUCT.md).

## License

[MIT](https://github.com/BoBoBaSs84/BB84.Eventing/blob/main/LICENSE)
