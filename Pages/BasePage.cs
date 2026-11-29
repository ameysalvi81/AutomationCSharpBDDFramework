using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Pages
{
    public class BasePage
    {
        protected readonly IWebDriver driver;

        public BasePage(IWebDriver driver)
        {
            this.driver = driver;
        }
        protected void Click(By locator)
        {
            WaitUtility.WaitForClickable(driver, locator, 10).Click();
        }

        protected void Type(By locator, string text)
        {
            IWebElement element = WaitUtility.WaitForVisibility(driver, locator, 10);
            element.Clear();
            element.SendKeys(text);
        }

        protected string GetText(By locator)
        {
            return WaitUtility.WaitForVisibility(driver, locator, 10).Text;
        }

        protected bool IsDisplayed(By locator)
        {
            try
            {
                return WaitUtility.WaitForVisibility(driver, locator, 10).Displayed;
            }
            catch
            {
                return false;
            }
        }

        protected string GetAttribute(By locator,string attributeName)
        {
            return WaitUtility.WaitForVisibility(driver, locator, 10).GetAttribute(attributeName);
        }

        protected void Clear(By locator)
        {
            WaitUtility.WaitForVisibility(driver, locator, 10).Clear();
        }

        protected void SelectDropdownByText(By locator,string visibleText)
        {
            SelectElement dropdown = new SelectElement(WaitUtility.WaitForVisibility(driver,locator,10));
            dropdown.SelectByText(visibleText);
        }

        protected void SelectDropdownByValue(By locator,string value)
        {
            SelectElement dropdown = new SelectElement(WaitUtility.WaitForVisibility(driver,locator,10));
            dropdown.SelectByValue(value);
        }

        protected void JavaScriptClick(By locator)
        {
            IWebElement element = WaitUtility.WaitForVisibility(driver,locator,10);
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();",element);
        }

        protected void ScrollIntoView(By locator)
        {
            IWebElement element = WaitUtility.WaitForVisibility(driver,locator,10);
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }

        protected void Check(By locator)
        {
            IWebElement element = WaitUtility.WaitForVisibility(driver, locator, 10);

            if (!element.Selected)
            {
                element.Click();
            }
        }

        protected void Uncheck(By locator)
        {
            IWebElement element = WaitUtility.WaitForVisibility(driver, locator, 10);

            if (element.Selected)
            {
                element.Click();
            }
        }

    }
}