using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace Automation_Framework.Src.Library.Utility
{
    public class BasePage
    {
        public static readonly string POUND_SIGN = "\u00A3";
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(BasePage));

        protected IWebDriver driver;
        protected AppiumDriver<IWebElement> appiumDriver;
        //protected WindowsDriver<WindowsElement> windowsDriver;

        protected readonly ScenarioContext scenarioContext;

        public BasePage(IWebDriver driver, ScenarioContext scenarioContext = null)
        {
            this.driver = driver;
            this.scenarioContext = scenarioContext;
        }

        public BasePage(AppiumDriver<IWebElement> appiumDriver, ScenarioContext scenarioContext)
        {
            this.appiumDriver = appiumDriver;
            this.scenarioContext = scenarioContext;
        }

        //public BasePage(WindowsDriver<WindowsElement> windowsDriver, ScenarioContext scenarioContext)
        //{
        //    this.windowsDriver = windowsDriver;
        //    this.scenarioContext = scenarioContext;
        //}

        public void LaunchUrl(string url)
        {
            driver.Navigate().GoToUrl(GetProperty(url));
        }

        public string GetProperty(string key)
        {
            string value = ConfigFileReader.GetInstance().GetProperty(key);
            if (string.IsNullOrEmpty(value))
            {
                log.Warn($"Property key [{key}] not found in config file");
                return key;
            }
            return value;
        }

        public long GetLongProperty(string key)
        {
            return long.Parse(GetProperty(key));
        }

        public int GetIntProperty(string key)
        {
            return int.Parse(GetProperty(key));
        }

        public long GetTimeoutWait()
        {
            return long.Parse(GetProperty("timeoutWait"));
        }

        public void UntilElementIsVisible(IWebElement webElement)
        {
            UntilElementIsVisible(webElement, GetTimeoutWait());
        }

        public void UntilElementIsVisible(IWebElement webElement, long timeOutInSeconds)
        {
            var webDriverWait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeOutInSeconds));
            webDriverWait.Until(ExpectedConditions.ElementIsVisible((By)webElement));
        }

        public void UntilElementIsInvisible(IWebElement webElement, long timeOutInSeconds)
        {
            var webDriverWait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeOutInSeconds));
            webDriverWait.Until(ExpectedConditions.InvisibilityOfElementLocated((By)webElement));
        }

        public DateTime GetLocalDate(string date)
        {
            if (date.Equals("NextDay", StringComparison.OrdinalIgnoreCase))
            {
                return DateTime.Now.AddDays(1);
            }
            else if (date.Equals("NextWeekMonday", StringComparison.OrdinalIgnoreCase))
            {
                DateTime today = DateTime.Today;
                DayOfWeek currentDay = today.DayOfWeek;
                int daysUntilNextMonday = ((int)DayOfWeek.Monday - (int)currentDay + 7) % 7;
                DateTime nextMonday = today.AddDays(daysUntilNextMonday);

                return nextMonday;
            }
            return DateTime.Now;
        }

        public void SelectDropdownText(IWebElement webElement, string selectedOption)
        {
            var select = new SelectElement(webElement);
            select.SelectByText(selectedOption);
        }

        public void SelectDropdownValue(IWebElement webElement, string selectedOption)
        {
            var select = new SelectElement(webElement);
            select.SelectByValue(selectedOption);
        }

        public void ExecuteJavaScript(IWebElement webElement)
        {
            try
            {
                IJavaScriptExecutor executor = (IJavaScriptExecutor)driver;
                executor.ExecuteScript("arguments[0].click();", webElement);
            }
            catch (Exception e)
            {
                log.Info("Element not found", e);
            }
        }

        public void ExecuteJavaScriptSetDate(IWebElement webElement, string dateInput)
        {
            try
            {
                IJavaScriptExecutor executor = (IJavaScriptExecutor)driver;
                executor.ExecuteScript("arguments[0].value = arguments[1];", webElement, dateInput);
            }
            catch (Exception e)
            {
                log.Info("Element not found", e);
            }
        }

        public void SwitchToFrame(string frameNameOrId)
        {
            try
            {
                driver.SwitchTo().Frame(frameNameOrId);
            }
            catch (Exception e)
            {
                log.Info("Frame not found", e);
            }
        }

        public void ScrollDown()
        {
            try
            {
                IJavaScriptExecutor executor = (IJavaScriptExecutor)driver;
                executor.ExecuteScript("window.scrollBy(0,350)", "");
            }
            catch (Exception e)
            {
                log.Info("Element not found", e);
            }
        }

        public void ScrollIntoView(IWebElement webElement)
        {
            try
            {
                IJavaScriptExecutor executor = (IJavaScriptExecutor)driver;
                executor.ExecuteScript("arguments[0].scrollIntoView(true);", webElement);
            }
            catch (Exception e)
            {
                log.Info("Element not available", e);
            }
        }

        public void Sleep(long seconds)
        {
            var action = new Actions(driver);
            action.Pause(TimeSpan.FromSeconds(seconds)).Build().Perform();
        }

        public bool IsElementDisplayed(IWebElement webElement)
        {
            try
            {
                return webElement.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public bool IsElementEnabled(IWebElement webElement)
        {
            try
            {
                return webElement.Enabled;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public bool IsElementClickable(IWebElement webElement, long timeOutInSeconds)
        {
            try
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeOutInSeconds));
                wait.Until(ExpectedConditions.ElementToBeClickable((By)webElement));
                ExecuteJavaScript(webElement);
                return true;
            }
            catch (Exception e)
            {
                log.Info("Element not clickable", e);
                return false;
            }
        }
    }

}
