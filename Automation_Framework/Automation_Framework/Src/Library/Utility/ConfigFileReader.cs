using Automation_Framework.Src.Library.Enums;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Automation_Framework.Src.Library.Utility
{
    public class ConfigFileReader
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(typeof(ConfigFileReader));
        private static readonly ConfigFileReader configFileReader = new ConfigFileReader();
        //private static readonly string FILE = "src/test/resources/web_config_ASA.properties";

        public static string getProperty(string key)
        {
            string binPath = AppDomain.CurrentDomain.BaseDirectory;
            string mainProjectPath = Path.GetFullPath(Path.Combine(binPath, "..", "..", ".."));

            string jsonFilePath = Path.Combine(mainProjectPath, "src", "Properties", "AppSetting.json");

            // Set up configuration
            IConfiguration _configuration = new ConfigurationBuilder()
                .AddJsonFile(jsonFilePath) // Specify the path to your appsettings.json file
                .Build();

            return _configuration["MyConfig:" + key].ToString();
        }

        public static ConfigFileReader GetInstance()
        {
            return configFileReader;
        }

        public DriverTypeEnum GetBrowser()
        {
            string browserName = getProperty("browser");
            switch (browserName)
            {
                case "Chrome":
                    return DriverTypeEnum.CHROME;
                case "Firefox":
                    return DriverTypeEnum.FIREFOX;
                case "Edge":
                    return DriverTypeEnum.EDGE;
                case "Safari":
                    return DriverTypeEnum.SAFARI;
                default:
                    throw new ArgumentException("Browser name key value in configuration file is not matched: " + browserName);
            }
        }

        public EnvironmentTypeEnum GetEnvironment()
        {
            string environmentName = getProperty("environment");
            switch (environmentName)
            {
                case "local":
                    return EnvironmentTypeEnum.LOCAL;
                case "remote":
                    return EnvironmentTypeEnum.REMOTE;
                default:
                    throw new ArgumentException("Environment type key value in configuration file is not matched: " + environmentName);
            }
        }

        public string GetProperty(string key)
        {
            return getProperty(key);
        }

        private void InitAllureEnvironment()
        {
            new AllureEnvironmentUtil().SetAllureEnvironment(
                new Dictionary<string, string>
                {
                    ["Project"] = GetProperty("Project"),
                    ["Environment"] = GetProperty("Environment"),
                    ["Platform"] = GetProperty("Platform")
                }, GetProperty("allure-results"));
        }
    }

}
