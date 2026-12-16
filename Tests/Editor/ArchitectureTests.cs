using System;
using System.Linq;
using NUnit.Framework;
using Woerkflow.Data;

namespace Woerkflow.Tests.Data.Tests.Editor
{
    public class ArchitectureTests
    {
        [Test]
        public void DataOperations_HasNoDomainOrUnityDependencies()
        {
            var references = typeof(DataOperations)
                .Assembly
                .GetReferencedAssemblies();

            var invalidReferences = references
                .Where(reference =>
                    reference.Name.StartsWith(
                        "MissionControl.",
                        StringComparison.Ordinal
                    )
                    || reference.Name.StartsWith(
                        "Unity",
                        StringComparison.Ordinal
                    )
                )
                .Select(reference => reference.Name)
                .ToArray();

            Assert.That(
                actual: invalidReferences,
                expression: Is.Empty
            );
        }
    }
}
