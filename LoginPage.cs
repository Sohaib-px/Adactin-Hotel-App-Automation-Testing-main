using AventStack.ExtentReports;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuhammadAreebIqbal_SP22_BSCS_0037_AdactinAutomation
{
    public class LoginPage : CorePage
    {
        #region Locators
        public static By usernameTXT = By.Id("username");
        public static By passwordTXT = By.Id("password");
        public static By LoginBtn = By.Id("login");
        #endregion

        #region Method
        public void Login(string url, string username, string password)
        {
            //Maximize the driver window
            driver.Manage().Window.Maximize();

            //go to url
            driver.Url = url;
            TakeScreenshot(Status.Pass, "Enter URL");
            // fill the user name
            driver.FindElement(usernameTXT).SendKeys(username);
            TakeScreenshot(Status.Pass, "Enter User Name");
            //fill the password
            driver.FindElement(passwordTXT).SendKeys(password);
            TakeScreenshot(Status.Pass, "Enter Password");
            //click on login button
            driver.FindElement(LoginBtn).Click();
            #endregion

        }

    }
}
