using AventStack.ExtentReports;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities
{
    public static class ReportTestManager
    {
        private static readonly ThreadLocal<ExtentTest> test = new();

        public static ExtentTest GetTest()
        {
            return test.Value!;
        }

        public static void SetTest(ExtentTest extentTest)
        {
            test.Value = extentTest;
        }

        public static void Unload()
        {
            test.Value = null;
        }
    }
}