using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports;
using BoDi;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;
using System.Diagnostics;
using System.Reflection;
using TechTalk.SpecFlow;
using Automation_Framework.Src.Library.Utility;
using System.IO;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Appium;
using log4net.Repository.Hierarchy;
using Microsoft.Extensions.Logging;
using Gherkin;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;
using NUnit.Framework.Internal;
using Automation_Framework.Src.Library.Pages;

namespace Automation_Framework.Src.Hooks
{
    [Binding]
    public sealed class Hooks : ExtentReport
    {
        // For additional details on SpecFlow hooks see http://go.specflow.org/doc-hooks
        private readonly IObjectContainer _container;

        private readonly DriverManager driverManager = DriverManager.GetInstance();

        public static WebDriver driver;

        private AppiumDriverCommand appiumDriver;

        //private WindowsDriver windowsDriver;

        private ScenarioContext scenarioContext;

        private static readonly String testDataUrl = "testDataUri";

        public Hooks(IObjectContainer container)
        {
            _container = container;
        }

        public static WebDriver getDriver()
        {
            return driver;
        }

        public AppiumDriverCommand getAppiumDriver()
        {
            return appiumDriver;
        }

        //find Windows Driver to run such test cases
        //public WindowsDriver getWindowsDriver()
        //{
        //    return windowsDriver;
        //}

        public ScenarioContext getScenarioContext()
        {
            return scenarioContext;
        }

        [BeforeScenario("@TestApi")]
        public void BeforeScenarioWithTag(ScenarioContext scenarioContext)
        {
            Console.WriteLine("Execution for @TestApi tag is started...");

            //Console.WriteLine("Scenario name = " + scenarioContext.ScenarioInfo.Title);
            APIRequest.AccessTokenGenerationSkipped = String.Empty;
        }


        public static void ExecuteCommand(string Command)
        {
            new Process
            {
                StartInfo = new ProcessStartInfo("cmd.exe", "/K " + Command)
                {
                    UseShellExecute = true
                }
            }.Start();

        }


        [BeforeScenario(Order = 1)]
        public void FirstBeforeScenario()
        {
            // Example of ordering the execution of hooks
            // See https://docs.specflow.org/projects/specflow/en/latest/Bindings/Hooks.html?highlight=order#hook-execution-order

            //TODO: implement logic that has to run before executing each scenario
        }


        internal void SelectBrowser(BrowserType browserType)
        {
            switch (browserType)
            {
                case BrowserType.Chrome:
                    ChromeOptions option = new ChromeOptions();
                    option.AddArgument("--headless");
                    break;
                case BrowserType.Firefox:
                    var driverDir = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                    FirefoxDriverService service = FirefoxDriverService.CreateDefaultService(driverDir, "geckodriver.exe");
                    service.FirefoxBinaryPath = @"C:\Program Files (x86)\Mozilla Firefox\firefox.exe";
                    service.HideCommandPromptWindow = true;
                    service.SuppressInitialDiagnosticInformation = true;
                    break;
                case BrowserType.IE:
                    break;
                default:
                    break;
            }
        }

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            Console.WriteLine("Running before test run...");
            ExtentReportInit();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            Console.WriteLine("Running after test run...");
            ExtentReportTearDown();
            ExecuteCommand("livingdoc test-assembly Automation_Framework.dll -t TestExecution.json && exit");
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            string testResultPath = dir.Replace("bin\\Debug\\net6.0", "TestResults");

            //ExecuteCommand("mstest /testcontainer:IncedoAutomation.dll /ResultsFile:TestResult.trx && exit");
            //ExecuteCommand("specflow.exe mstestexecutionreport \"C:\\Users\\blah\\Documents\\Visual Studio 2015\\Projects\\MyProject\\MyProject\\MyProject.csproj\" /out:MyResult.html /testresult:TestResult.trx");

        }

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featureContext)
        {
            Console.WriteLine("Running before feature...");
            _feature = _extentReports.CreateTest<Feature>(featureContext.FeatureInfo.Title);
        }



        [BeforeScenario(Order = 1)]
        public void FirstBeforeScenario(ScenarioContext scenarioContext)
        {
            Console.WriteLine("Execution for @TestApi tag is started...");
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            _container.RegisterInstanceAs<IWebDriver>(driver);
            _scenario = _feature.CreateNode<Scenario>(scenarioContext.ScenarioInfo.Title);
        }


        [AfterStep]
        public void AfterStep(ScenarioContext scenarioContext)
        {
            Console.WriteLine("Running after step....");
            string stepType = scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
            string stepName = scenarioContext.StepContext.StepInfo.Text;

            var driver = _container.Resolve<IWebDriver>();

            //When scenario passed
            if (scenarioContext.TestError == null)
            {
                if (stepType == "Given")
                {
                    _scenario.CreateNode<Given>(stepName);
                }
                else if (stepType == "When")
                {
                    _scenario.CreateNode<When>(stepName);
                }
                else if (stepType == "Then")
                {
                    _scenario.CreateNode<Then>(stepName);
                }
                else if (stepType == "And")
                {
                    _scenario.CreateNode<And>(stepName);
                }
            }

            bool isWebUITest = false;
            //When scenario fails
            if (scenarioContext.TestError != null && isWebUITest)
            {

                if (stepType == "Given")
                {
                    _scenario.CreateNode<Given>(stepName).Fail(scenarioContext.TestError.Message,
                        MediaEntityBuilder.CreateScreenCaptureFromPath(addScreenshot(driver, scenarioContext)).Build());
                }
                else if (stepType == "When")
                {
                    _scenario.CreateNode<When>(stepName).Fail(scenarioContext.TestError.Message,
                        MediaEntityBuilder.CreateScreenCaptureFromPath(addScreenshot(driver, scenarioContext)).Build());
                }
                else if (stepType == "Then")
                {
                    _scenario.CreateNode<Then>(stepName).Fail(scenarioContext.TestError.Message,
                        MediaEntityBuilder.CreateScreenCaptureFromPath(addScreenshot(driver, scenarioContext)).Build());
                }
                else if (stepType == "And")
                {
                    _scenario.CreateNode<And>(stepName).Fail(scenarioContext.TestError.Message,
                        MediaEntityBuilder.CreateScreenCaptureFromPath(addScreenshot(driver, scenarioContext)).Build());
                }
            }
            else if (scenarioContext.TestError != null && !isWebUITest)
            {

                if (stepType == "Given")
                {
                    _scenario.CreateNode<Given>(stepName).Fail(scenarioContext.TestError.Message);
                }
                else if (stepType == "When")
                {
                    _scenario.CreateNode<When>(stepName).Fail(scenarioContext.TestError.Message);
                }
                else if (stepType == "Then")
                {
                    _scenario.CreateNode<Then>(stepName).Fail(scenarioContext.TestError.Message);
                }
                else if (stepType == "And")
                {
                    _scenario.CreateNode<And>(stepName).Fail(scenarioContext.TestError.Message);
                }
            }
        }

        [AfterScenario]
        public void AfterScenario()
        {
            Console.WriteLine("Running after scenario...");
            var driver = _container.Resolve<IWebDriver>();

            if (driver != null)
            {
                driver.Quit();
            }
        }

    }
    enum BrowserType
    {
        Chrome,
        Firefox,
        IE
    }
}