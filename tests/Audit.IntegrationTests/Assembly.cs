using Erp.TestKits;
using Xunit.Sdk;
using Xunit.v3;

[assembly: AssemblyFixture(typeof(TestDatabase))]
[assembly: Parallelization(Mode = ParallelMode.None)] // The tests share one clock.
