using Automation_Framework.Src.Library.Enums;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Safari;
using OpenQA.Selenium;
using WebDriverManager.DriverConfigs.Impl;

namespace Automation_Framework.Src.Library.Utility
{
    public class DriverManager
    {
        private static DriverManager driverManager = new DriverManager();

        private IWebDriver webDriver;
        private readonly DriverTypeEnum driverTypeEnum;
        private readonly EnvironmentTypeEnum environmentTypeEnum;

        private DriverManager()
        {
            driverTypeEnum = ConfigFileReader.GetInstance().GetBrowser();
            environmentTypeEnum = ConfigFileReader.GetInstance().GetEnvironment();
        }

        private IWebDriver CreateLocalDriver()
        {
            switch (driverTypeEnum)
            {
                case DriverTypeEnum.CHROME:
                    new ChromeDriver();
                    ChromeOptions chromeOptions = new ChromeOptions();
                    chromeOptions.AddArguments("--remote-allow-origins=*");
                    var chromePrefs = new Dictionary<string, object>
                    {
                        { "profile.default_content_settings.popups", 0 },
                        { "profile.default_content_setting_values.notifications", 2 },
                        { "download.default_directory", FileUtil.GetDownloadPath() },
                        { "plugins.always_open_pdf_externally", true }
                    };

                    chromeOptions.AddUserProfilePreference("prefs", chromePrefs);
                    chromeOptions.AddArguments("--disable-notifications");

                    webDriver = new ChromeDriver(chromeOptions);
                    webDriver.Manage().Window.Maximize();
                    webDriver.Manage().Cookies.DeleteAllCookies();
                    webDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
                    break;
                case DriverTypeEnum.FIREFOX:
                    new FirefoxDriver();
                    FirefoxOptions firefoxOptions = new FirefoxOptions();
                    firefoxOptions.AddArguments("--headless");
                    webDriver = new FirefoxDriver(firefoxOptions);
                    break;
                case DriverTypeEnum.EDGE:
                    new EdgeDriver();
                    webDriver = new EdgeDriver();
                    break;
                case DriverTypeEnum.SAFARI:
                    webDriver = new SafariDriver();
                    break;
                default:
                    throw new ArgumentException("Invalid web driver provided: " + driverTypeEnum);
            }
            return webDriver;
        }

        private IWebDriver CreateRemoteDriver()
        {
            throw new ArgumentException("Remote web driver is not yet implemented");
        }

        private IWebDriver CreateDriver()
        {
            if (environmentTypeEnum == EnvironmentTypeEnum.LOCAL)
            {
                webDriver = CreateLocalDriver();
            }
            else if (environmentTypeEnum == EnvironmentTypeEnum.REMOTE)
            {
                webDriver = CreateRemoteDriver();
            }
            return webDriver;
        }

        public IWebDriver GetDriver()
        {
            if (webDriver == null) webDriver = CreateDriver();
            return webDriver;
        }

        public void CloseDriver()
        {
            webDriver.Quit();
            webDriver = null;
        }

        public static DriverManager GetInstance()
        {
            return driverManager;
        }
    }
}
