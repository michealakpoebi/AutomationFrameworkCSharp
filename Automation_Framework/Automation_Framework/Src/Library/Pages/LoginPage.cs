using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using NUnit.Framework;
using Automation_Framework.Src.Library.Utility;

namespace Automation_Framework.Src.Library.Pages
{
   
    public class LoginPage : BasePage
    {
        [FindsBy(How = How.Name, Using = "username")]
        private readonly IWebElement usernameTxt;

        [FindsBy(How = How.Name, Using = "password")]
        private readonly IWebElement passwordTxt;

        [FindsBy(How = How.XPath, Using = "//button[@type='submit']")]
        private readonly IWebElement loginBtn;

        [FindsBy(How = How.XPath, Using = "//h6[normalize-space()='Dashboard']")]
        private readonly IWebElement dashboardPageHeading;

        public LoginPage(IWebDriver driver, ScenarioContext scenarioContext) : base(driver, scenarioContext)
        {
        }

        public void Login(string username, string password)
        {
            usernameTxt.Clear();
            usernameTxt.SendKeys(GetProperty(username));
            passwordTxt.Clear();
            passwordTxt.SendKeys(GetProperty(password));
            loginBtn.Click();
        }

        public void VerifyPageHeading()
        {
            Assert.That(IsElementDisplayed(dashboardPageHeading), "Dashboard page not displayed or heading does not match");
        }
    }

}
