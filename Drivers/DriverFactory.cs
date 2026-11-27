using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Drivers;

    public static class DriverFactory
    {
        private static IWebDriver driver;

        public static IWebDriver GetDriver()
        {
            if (driver == null)
            {
                string browser = ConfigReader.GetBrowser().ToLower();
                bool headless = ConfigReader.GetHeadless();
                int width = ConfigReader.GetWindowWidth();
                int height = ConfigReader.GetWindowHeight();

                switch (browser)
                {
                    case "chrome":
                        ChromeOptions chromeOptions = new ChromeOptions();
                        if (headless)
                        {
                            chromeOptions.AddArgument("--headless=new");
                            chromeOptions.AddArgument($"--window-size={width},{height}");
                        }
                        driver = new ChromeDriver(chromeOptions);
                        break;

                    case "edge":
                        EdgeOptions edgeOptions = new EdgeOptions();
                        if (headless)
                        {
                            edgeOptions.AddArgument("--headless=new");
                            edgeOptions.AddArgument($"--window-size={width},{height}");
                        }
                        driver = new EdgeDriver(edgeOptions);
                        break;

                    case "firefox":
                        FirefoxOptions firefoxOptions = new FirefoxOptions();

                        if (headless)
                        {
                            firefoxOptions.AddArgument("--headless");
                        }

                        driver = new FirefoxDriver(firefoxOptions);

                        if (headless)
                        {
                            driver.Manage().Window.Size = new System.Drawing.Size(width, height);
                        }
                        break;
                    default:
                        throw new Exception("Unsupported Browser : " + browser);
                }

                if (!headless)
                {
                    driver.Manage().Window.Maximize();
                }

                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(ConfigReader.GetImplicitWait());
            }
            return driver;
        }

        public static void QuitDriver()
        {
            if (driver != null)
            {
                driver.Quit();
                driver = null;
            }
        }
    }

