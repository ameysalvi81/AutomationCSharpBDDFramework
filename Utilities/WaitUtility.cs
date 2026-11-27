using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities;

public static class WaitUtility
{
    public static IWebElement WaitForVisibility(IWebDriver driver,By locator,int timeout)
    {
        WebDriverWait wait = new(driver, TimeSpan.FromSeconds(timeout));

        return wait.Until(d =>
        {
            try
            {
                IWebElement element = d.FindElement(locator);
                return element.Displayed ? element : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
            catch (StaleElementReferenceException)
            {
                return null;
            }
        })!;
    }

    public static IWebElement WaitForClickable(IWebDriver driver, By locator, int timeout)
    {
        WebDriverWait wait = new(driver, TimeSpan.FromSeconds(timeout));

        return wait.Until(d =>
        {
            try
            {
                IWebElement element = d.FindElement(locator);
                return element.Displayed && element.Enabled ? element : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
            catch (StaleElementReferenceException)
            {
                return null;
            }
        })!;
    }

    public static bool WaitForTitle(IWebDriver driver, string title, int timeout)
    {
        WebDriverWait wait = new(driver, TimeSpan.FromSeconds(timeout));

        return wait.Until(d => d.Title.Contains(title));
    }

    public static bool WaitForUrl(IWebDriver driver, string partialUrl, int timeout)
    {
        WebDriverWait wait = new(driver, TimeSpan.FromSeconds(timeout));

        return wait.Until(d => d.Url.Contains(partialUrl));
    }

    public static bool WaitForElementToDisappear(IWebDriver driver,By locator,int timeout)
    {
        WebDriverWait wait =new(driver, TimeSpan.FromSeconds(timeout));

        return wait.Until(d =>
        {
            try
            {
                return !d.FindElement(locator).Displayed;
            }
            catch (NoSuchElementException)
            {
                return true;
            }
        });
    }

    public static void WaitForPageLoad(IWebDriver driver,int timeout)
    {
        WebDriverWait wait =new(driver, TimeSpan.FromSeconds(timeout));

        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
    }
}