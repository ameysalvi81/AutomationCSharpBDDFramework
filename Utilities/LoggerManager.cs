using Serilog;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities
{
    public static class LoggerManager
    {
        static LoggerManager()
        {
            string executionFolder = ExecutionContext.GetExecutionFolder();
            string logPath = Path.Combine(executionFolder, "logs", $"ExecutionLog_{ExecutionContext.GetExecutionTimestamp()}.log");
            FileUtility.CreateFolderIfNotExists(Path.GetDirectoryName(logPath)!);
            Log.Logger = new LoggerConfiguration().WriteTo.File(logPath).CreateLogger();
        }

        public static ILogger GetLogger<T>()
        {
            return Log.ForContext<T>();
        }

    }
}
