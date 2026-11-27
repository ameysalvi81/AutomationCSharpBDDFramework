using OpenQA.Selenium;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities
{
    public static class ScreenshotUtility
    {
        public static string CaptureScreenshot(IWebDriver driver, string testName)
        {
            string executionFolder = ExecutionContext.GetExecutionFolder();
            string screenshotFolder = Path.Combine(executionFolder, "screenshots");
            FileUtility.CreateFolderIfNotExists(screenshotFolder);

            string fileName = $"{testName}_{ExecutionContext.GetExecutionTimestamp()}.png";

            string filePath = Path.Combine(screenshotFolder, fileName);

            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();

            screenshot.SaveAsFile(filePath);

            return filePath;        
        }
    }
}
