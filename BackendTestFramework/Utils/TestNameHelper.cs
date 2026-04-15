using NUnit.Framework;

namespace BackendTestFramework.Utils
{
    public static class TestNameHelper
    {
        public static string GetTestName()
        {
            return TestContext.CurrentContext.Test.Name;
        }

        public static string GetTestClassName()
        {
            var CurrentTest = TestContext.CurrentContext.Test;
            var classNameOnly = CurrentTest.ClassName?.Split('.').Last();
            return classNameOnly;
        }

        public static string GetTestAssembly()
        {
            return TestContext.CurrentContext.Test.FullName;
        }

        public static string GetTestMethodName()
        {
            return TestContext.CurrentContext.Test.MethodName;
        }
    }
}