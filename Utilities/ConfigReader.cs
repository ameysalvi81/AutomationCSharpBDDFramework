using Microsoft.Extensions.Configuration;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities
{
    public static class ConfigReader
    {
        private static IConfigurationRoot config;

        private static readonly string environment =
            Environment.GetEnvironmentVariable("ENVIRONMENT") ?? "Test";

        static ConfigReader()
        {
            config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile($"appsettings.{environment}.json", optional: false)
                .Build();
        }

        public static string GetBrowser()
        {
            return config["Browser"];
        }

        public static string GetBaseUrl()
        {
            return config["Url"];
        }

        public static bool GetHeadless()
        {
            return bool.Parse(config["Headless"]);
        }

        public static int GetImplicitWait()
        {
            return int.Parse(config["ImplicitWait"]);
        }

        public static int GetWindowWidth()
        {
            return int.Parse(config["WindowWidth"]);
        }

        public static int GetWindowHeight()
        {
            return int.Parse(config["WindowHeight"]);
        }

        public static string GetEnvironment()
        {
            return environment;
        }
    }
}
