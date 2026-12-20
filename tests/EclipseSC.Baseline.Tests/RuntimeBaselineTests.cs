using System.Reflection;
using System.Runtime.Versioning;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EclipseSC.Baseline.Tests;

[TestClass]
public sealed class RuntimeBaselineTests
{
    [TestMethod]
    public void TestAssemblyTargetsNet10()
    {
        var targetFramework = Assembly
            .GetExecutingAssembly()
            .GetCustomAttribute<TargetFrameworkAttribute>()
            ?.FrameworkName;

        Assert.AreEqual(".NETCoreApp,Version=v10.0", targetFramework);
    }

    [TestMethod]
    public void TestRunnerUsesNet10Runtime()
    {
        Assert.AreEqual(10, Environment.Version.Major);
    }
}
