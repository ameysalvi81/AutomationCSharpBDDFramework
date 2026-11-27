using AutomationFramework_CSharpDotNetCoreNUnitBDD.Drivers;
using AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities;
using AventStack.ExtentReports;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using Reqnroll;
using Serilog;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Hooks
{
    [Binding]
    public class Hooks
    {
        private static ExtentReports extent;
        private ILogger log;

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            extent = ReportManager.GetInstance();
        }

        [BeforeScenario]
        public void BeforeScenario(ScenarioContext scenarioContext)
        {
            ReportTestManager.SetTest(extent.CreateTest(scenarioContext.ScenarioInfo.Title));

            log = LoggerManager.GetLogger();
            log.Information("Starting Browser Setup");

            DriverFactory.GetDriver();
            log.Information("Browser launched Successfully");
        }

        [AfterScenario]
        public void AfterScenario()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;

            if (status == TestStatus.Passed)
            {
                ReportTestManager.GetTest().Pass("Scenario Passed");
            }
            else
            {
                IWebDriver driver = DriverFactory.GetDriver();
                string screenshotPath = ScreenshotUtility.CaptureScreenshot(driver, TestContext.CurrentContext.Test.Name);
                ReportTestManager.GetTest().Fail("Scenario Failed").AddScreenCaptureFromPath(screenshotPath);
            }


            log.Information("Closing Browser");
            DriverFactory.QuitDriver();

            log.Information("Browser Closed");
            ReportTestManager.Unload();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            extent.Flush();
        }
    }
}