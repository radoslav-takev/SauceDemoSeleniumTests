using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/* 
 * Run up to 3 test classes at once
 * Different classes run in parallel, but tests within the same class run sequentially
 * General Setup and Cleanup
 */ 

[assembly: Parallelize(Workers = 3, Scope = ExecutionScope.ClassLevel)]

namespace SauceDemoTests
{
    [TestClass]
    public static class MSTestSettings
    {
        [AssemblyInitialize]
        public static void GlobalSetup(TestContext context)
        {
            TestContext = context;
            TestContext.WriteLine("=== Global Test Setup Started ===");
        }

        [AssemblyCleanup]
        public static void GlobalCleanup()
        {
            TestContext.WriteLine("=== Global Test Cleanup Completed ===");
        }

        public static TestContext TestContext { get; private set; }
    }
}