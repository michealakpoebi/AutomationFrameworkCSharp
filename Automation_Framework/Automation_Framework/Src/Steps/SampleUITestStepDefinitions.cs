using Automation_Framework.Src.Library.Pages;
using Automation_Framework.Src.Library.Utility;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using OpenQA.Selenium;
using RestSharp;
using System;
using TechTalk.SpecFlow;
using WebDriverManager.Models.Chrome;

namespace Automation_Framework.Src.Steps
{
    [Binding]
    public class SampleUITestStepDefinitions
    {
        IWebDriver driver;
        [Given(@"Launching Browser as Google Chrome with URL as ""([^""]*)""")]
        public void GivenLaunchingBrowserAsGoogleChromeWithURLAs(string urlPath)
        {
            driver = Hooks.Hooks.getDriver();
            driver.Navigate().GoToUrl(urlPath);
        }

        [When(@"Search text as ""([^""]*)""")]
        public void WhenSearchTextAs(string value)
        {
            // Find an element by XPath
            IWebElement element = driver.FindElement(By.XPath("//textarea[@name='q']"));
            element.SendKeys(value);
            element.SendKeys("\n");
        }

        [Then(@"Verify Google Search Result")]
        public void ThenVerifyGoogleSearchResult()
        {
            Thread.Sleep(3000);
            Console.WriteLine("Wait for results");
        }
    }
}
