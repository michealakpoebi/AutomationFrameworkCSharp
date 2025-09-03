using Automation_Framework.Src.Library.Utility;
using log4net;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace Automation_Framework.Src.Library.Pages
{
    public class CalculatorAppPage : BasePage
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(CalculatorAppPage));

        [FindsBy(How = How.XPath, Using = "//*[@AutomationId='AppName']")]
        private readonly IWebElement calculatorAppWindowName;

        [FindsBy(How = How.XPath, Using = "//*[@AutomationId='num2Button']")]
        private IWebElement twoBtn;

        [FindsBy(How = How.XPath, Using = "//*[@AutomationId='plusButton']")]
        private IWebElement plusBtn;

        [FindsBy(How = How.XPath, Using = "//*[@AutomationId='num4Button']")]
        private IWebElement fourBtn;

        [FindsBy(How = How.XPath, Using = "//*[@AutomationId='equalButton']")]
        private IWebElement equalsBtn;

        [FindsBy(How = How.XPath, Using = "//*[@AutomationId='CalculatorResults']")]
        private IWebElement calculatorResults;

        public CalculatorAppPage(IWebDriver driver, ScenarioContext scenarioContext) : base(driver, scenarioContext)
        {
        }

        public void VerifyCalculatorAppWindowDisplayed()
        {
            Assert.That(calculatorAppWindowName.Text.Contains("Calculator"), "Calculator App not displayed / launched!");
        }

        public void PerformAdditionOfTwoNumbers(int firstNumber, int secondNumber)
        {
            logger.Info($"Performing addition of {firstNumber} and {secondNumber}");
            twoBtn.Click();
            plusBtn.Click();
            fourBtn.Click();
            equalsBtn.Click();
        }

        public void VerifyAdditionResultOfTwoNumbers(int result)
        {
            Assert.That(calculatorResults.Text.Contains(result.ToString()), "Result does not match!");
        }
    }
}
