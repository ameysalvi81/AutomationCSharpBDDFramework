using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public static ILogger GetLogger()
        {
            return Log.Logger;
        }

    }
}
