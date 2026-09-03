# Service abstractions

Place presentation-facing contracts here (`IFooService`, `IFooProvider`).

The current codebase was originally static-service based. Windows implementations have been physically isolated under `Platform/Windows`; constructor-injected contracts should now be extracted feature-by-feature without moving native code back into ViewModels.
