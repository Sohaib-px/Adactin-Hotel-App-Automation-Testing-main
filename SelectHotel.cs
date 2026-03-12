using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AventStack.ExtentReports;

namespace MuhammadAreebIqbal_SP22_BSCS_0037_AdactinAutomation
{
    public class SelectHotel : CorePage
    {
        public static By radioBtnHotel = By.Id("radiobutton_0"); // first hotel
        public static By continueBtn = By.Id("continue");

        public void SelectHotelDetails()
        {
            TakeScreenshot(Status.Pass, "Select Hotel Page Loaded");

            driver.FindElement(radioBtnHotel).Click();
            TakeScreenshot(Status.Pass, "Selected first hotel");

            driver.FindElement(continueBtn).Click();
            TakeScreenshot(Status.Pass, "Clicked Continue to Booking");
        }
    }

}
