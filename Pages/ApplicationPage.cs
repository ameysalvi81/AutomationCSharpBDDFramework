using AutomationFramework_CSharpDotNetCoreNUnitBDD.Drivers;
using AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities;


namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Pages
{
    public class ApplicationPage : BasePage
    {
        public ApplicationPage() : base(DriverFactory.GetDriver())
        {
        }

        public void LaunchApplication()
        {
            driver.Navigate().GoToUrl(ConfigReader.GetBaseUrl());
        }

        public string GetPageTitle()
        {
            return driver.Title;
        }
    }
}