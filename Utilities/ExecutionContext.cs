namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities
{
    public static class ExecutionContext
    {
        private static readonly string executionTimestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

        public static string GetExecutionTimestamp()
        {
            return executionTimestamp;
        }

        public static string GetExecutionFolder()
        {
            return Path.Combine(FileUtility.GetProjectRoot(), "test-output", DateTime.Now.Year.ToString(), DateTime.Now.Month.ToString("D2"), DateTime.Now.Day.ToString("D2"));
        }
    }
}
