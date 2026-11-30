using Xunit;
using Xunit.Sdk;
using Xunit.v3;

// Temporary: the writer keeps its id registry in static state, so tests must not run in parallel.
// Remove this attribute as soon as the registry is no longer static.
[assembly: Parallelization(Mode = ParallelMode.None)]