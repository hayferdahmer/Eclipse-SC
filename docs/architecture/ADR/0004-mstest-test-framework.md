# ADR-0004: MSTest for the initial .NET test baseline

- Status: Accepted
- Date: 2026-12-20

## Context

Eclipse SC needs a supported test framework for unit and integration tests. The initial solution must be buildable in CI without introducing a large testing dependency stack.

## Decision

Use Microsoft's MSTest framework for the initial baseline. Pin test dependencies centrally in Directory.Packages.props and update them through reviewed dependency changes. Initial versions are MSTest.TestAdapter 4.5.3, MSTest.TestFramework 4.5.3 and Microsoft.NET.Test.Sdk 18.13.0, selected from current NuGet stable releases reviewed on 2026-12-20.

## Alternatives considered

- xUnit: mature and widely used; not selected for the initial baseline.
- NUnit: mature and capable; not selected for the initial baseline.
- Multiple frameworks: rejected because they add maintenance cost without a current project need.

## Consequences

- Tests use MSTest attributes and assertions.
- Test packages are centrally versioned.
- Framework upgrades require checking compatibility with the pinned .NET SDK and CI runner.
- This decision does not imply that all test categories already exist; the first baseline tests only verify the intended .NET 10 target/runtime. Feature-specific test suites are added with their implementation.
