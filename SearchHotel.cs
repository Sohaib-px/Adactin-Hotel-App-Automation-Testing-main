using AventStack.ExtentReports;
using OpenQA.Selenium;
using System;

namespace MuhammadAreebIqbal_SP22_BSCS_0037_AdactinAutomation
{
    public class SearchHotel : CorePage
    {
        
        #region Locators
        public static By locationTXT = By.Id("location");
        public static By hotelTXT = By.Id("hotels");
        public static By roomTypeTXT = By.Id("room_type");
        public static By noOfRoomsTXT = By.Id("room_nos");
        public static By checkInTXT = By.Id("datepick_in");
        public static By checkOutTXT = By.Id("datepick_out");
        public static By adultsTXT = By.Id("adult_room");
        public static By childrenTXT = By.Id("child_room");
        public static By searchBTN = By.Id("Submit");
        #endregion

        #region Method
        public void SearchHotelDetails(
            string location,
            string hotel,
            string roomType,
            string noOfRooms,
            string checkIn,
            string checkOut,
            string adults,
            string children)
        {
            // Select Location
            driver.FindElement(locationTXT).SendKeys(location);
            TakeScreenshot(Status.Pass, "Select Location");

            // Select Hotel
            driver.FindElement(hotelTXT).SendKeys(hotel);
            TakeScreenshot(Status.Pass, "Select Hotel");

            // Select Room Type
            driver.FindElement(roomTypeTXT).SendKeys(roomType);
            TakeScreenshot(Status.Pass, "Select Room Type");

            // Select Number of Rooms
            driver.FindElement(noOfRoomsTXT).SendKeys(noOfRooms);
            TakeScreenshot(Status.Pass, "Select Number of Rooms");

            // Enter Check-In Date
            driver.FindElement(checkInTXT).Clear();
            driver.FindElement(checkInTXT).SendKeys(checkIn);
            TakeScreenshot(Status.Pass, "Enter Check-In Date");

            // Enter Check-Out Date
            driver.FindElement(checkOutTXT).Clear();
            driver.FindElement(checkOutTXT).SendKeys(checkOut);
            TakeScreenshot(Status.Pass, "Enter Check-Out Date");

            // Select Adults
            driver.FindElement(adultsTXT).SendKeys(adults);
            TakeScreenshot(Status.Pass, "Select Adults per Room");

            // Select Children
            driver.FindElement(childrenTXT).SendKeys(children);
            TakeScreenshot(Status.Pass, "Select Children per Room");

            // Click Search
            driver.FindElement(searchBTN).Click();
            TakeScreenshot(Status.Pass, "Click Search Button");
        }
        #endregion
    }
}
