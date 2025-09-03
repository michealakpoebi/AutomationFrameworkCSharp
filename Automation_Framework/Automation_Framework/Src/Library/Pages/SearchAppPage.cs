using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using Automation_Framework.Src.Library.Utility;
using SoftAssertion;

namespace Automation_Framework.Src.Library.Pages
{
    public class SearchAppPage : BasePage
    {
        [FindsBy(How = How.Id, Using = "org.wikipedia.alpha:id/search_container")]
        private readonly IWebElement searchElement;

        [FindsBy(How = How.Id, Using = "org.wikipedia.alpha:id/search_src_text")]
        private readonly IWebElement insertTextElement;

        public SearchAppPage(IWebDriver driver, ScenarioContext scenarioContext) : base(driver, scenarioContext)
        {
        }

        public void SearchKeywordInApp(string keyword)
        {
            searchElement.Click();
            insertTextElement.SendKeys(keyword);
        }

        public void VerifySearchResultsReturned()
        {
            var softAssert = new SoftAssert();
            var allProductsName = appiumDriver.FindElements(By.ClassName("android.widget.TextView"));
            softAssert.IsTrue(allProductsName.Count > 0);
            softAssert.VerifyAll();
        }
    }
}
