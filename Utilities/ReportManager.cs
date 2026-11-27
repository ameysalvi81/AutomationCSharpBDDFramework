using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities;

public static class ReportManager
{
    private static ExtentReports extent;
    public static ExtentTest test;

    public static ExtentReports GetInstance()
    {
        if (extent == null)
        {
            string executionFolder = ExecutionContext.GetExecutionFolder();
            string reportPath = Path.Combine(executionFolder, "reports", $"ExtentReport_{ExecutionContext.GetExecutionTimestamp()}.html");
            FileUtility.CreateFolderIfNotExists(Path.GetDirectoryName(reportPath)!);
            ExtentSparkReporter spark = new(reportPath);
            extent = new ExtentReports();
            extent.AttachReporter(spark);
            extent.AddSystemInfo("Framework","Selenium C#");
            extent.AddSystemInfo("Tester","Amey");
        }
        return extent;
    }
}