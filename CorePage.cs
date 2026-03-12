using AventStack.ExtentReports;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuhammadAreebIqbal_SP22_BSCS_0037_AdactinAutomation
{
    public class CorePage
    {
        public static IWebDriver driver;

        public static IWebDriver SeleniumInIt()
        {
            IWebDriver chromeDriver = new ChromeDriver();
            driver = chromeDriver;
            return driver;
        }

        public static void TakeScreenshot(Status status, string stepDetail)
        {
            string path = @"C:\Users\mmk\source\repos\MuhammadAreebIqbal_SP22-BSCS-0037_AdactinAutomation\TestExecutionReport\images\" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".png";

            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            File.WriteAllBytes(path, screenshot.AsByteArray);
            ExtentReport.exChildTest.Log(status, stepDetail, MediaEntityBuilder
            .CreateScreenCaptureFromPath(path).Build());
        }

    }
}
