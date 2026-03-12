using AventStack.ExtentReports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace MuhammadAreebIqbal_SP22_BSCS_0037_AdactinAutomation
{
    [TestClass]
    public class TestExecution : ExtentReport
    {

        #region Setup and CleanUp
        public TestContext instance;
        public TestContext TestContext
        {
            set { instance = value; }
            get { return instance; }
        }
        #endregion
        [AssemblyInitialize]
        public static void AssemblyInIt(TestContext testContext)
        {
            string ResultFilePath = @"C:\Users\mmk\source\repos\MuhammadAreebIqbal_SP22-BSCS-0037_AdactinAutomation\TestExecutionReport\" + DateTime.Now.ToString("yyyyMMddHHmmss") + " .html";
            CreateReport(ResultFilePath);
        }

        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {


        }
        [ClassInitialize]
        public static void ClassInIt(TestContext testContext)
        {


        }
        [ClassCleanup]
        public static void ClassCleanUp()
        {

        }
        [TestInitialize]
        public void TestInIt()
        {
            CorePage.SeleniumInIt();
            exParentTest = extentReports.CreateTest(TestContext.TestName);

        }

        [TestCleanup]
        public void TestCleanUp()
        {
            //Close the driver window
            CorePage.driver.Close();
            extentReports.Flush();
        }


        LoginPage loginPage = new LoginPage();
        SearchHotel searchHotel = new SearchHotel();

        [TestMethod]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.XML","|DataDirectory|\\Data.xml","LoginWithValidData",DataAccessMethod.Sequential)]

        public void LoginWithValidData()
        {
            string url = TestContext.DataRow["url"].ToString();
            string username = TestContext.DataRow["username"].ToString();
            string password = TestContext.DataRow["password"].ToString();

            exChildTest = exParentTest.CreateNode("Valid Login");
            loginPage.Login(url, username, password);
            Thread.Sleep(3000);
            //assertion
            string actualText = CorePage.driver.FindElement(By.ClassName("welcome_menu")).Text;
            Assert.AreEqual("Welcome to Adactin Group of Hotels", actualText);

            Thread.Sleep(5000);


        }

        [TestMethod]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.XML", "|DataDirectory|\\Data.xml", "LoginWithInValidData", DataAccessMethod.Sequential)]
        public void LoginWithInValidData()
        {
            string url = TestContext.DataRow["url"].ToString();
            string username = TestContext.DataRow["username"].ToString();
            string password = TestContext.DataRow["password"].ToString();

            exChildTest = exParentTest.CreateNode("Invalid Login");
            loginPage.Login(url, username, password);
            //assertion
            string actualText = CorePage.driver.FindElement(By.ClassName("auth_error")).Text;
            Assert.AreEqual("Invalid Login details or Your Password might have expired. Click here to reset your password", actualText);

            Thread.Sleep(5000);

        }

        [TestMethod]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.XML", "|DataDirectory|\\Data.xml", "SearchHotelWithValidData", DataAccessMethod.Sequential)]
        public void SearchHotelWithValidData()
        {
            exChildTest = exParentTest.CreateNode("Search Hotel - Valid");

            string url = "https://adactinhotelapp.com/";
            string username = "mohsinmehboob13";
            string password = "3O33W2";

            loginPage.Login(url, username, password);
            Thread.Sleep(3000);

            string location = TestContext.DataRow["location"].ToString();
            string hotel = TestContext.DataRow["hotel"].ToString();
            string roomType = TestContext.DataRow["roomType"].ToString();
            string noOfRooms = TestContext.DataRow["noOfRooms"].ToString();
            string checkIn = TestContext.DataRow["checkIn"].ToString();
            string checkOut = TestContext.DataRow["checkOut"].ToString();
            string adults = TestContext.DataRow["adults"].ToString();
            string children = TestContext.DataRow["children"].ToString();

            searchHotel.SearchHotelDetails(location, hotel, roomType, noOfRooms, checkIn, checkOut, adults, children);

            string title = CorePage.driver.Title;
            Assert.AreEqual("Adactin.com - Select Hotel", title);
            Thread.Sleep(3000);
        }

        [TestMethod]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.XML", "|DataDirectory|\\Data.xml", "SearchHotelWithInvalidData", DataAccessMethod.Sequential)]
        public void SearchHotelWithInvalidData()
        {
            exChildTest = exParentTest.CreateNode("Login Before Invalid Hotel Search");

            string url = "https://adactinhotelapp.com/";
            string username = "mohsinmehboob13";  
            string password = "3O33W2";          

            loginPage.Login(url, username, password);
            Thread.Sleep(3000);

            exChildTest = exParentTest.CreateNode("Search Hotel - Invalid Data");

            string location = TestContext.DataRow["location"].ToString();     
            string hotel = TestContext.DataRow["hotel"].ToString();           
            string roomType = TestContext.DataRow["roomType"].ToString();     
            string noOfRooms = TestContext.DataRow["noOfRooms"].ToString();   
            string checkIn = TestContext.DataRow["checkIn"].ToString();
            string checkOut = TestContext.DataRow["checkOut"].ToString();
            string adults = TestContext.DataRow["adults"].ToString();
            string children = TestContext.DataRow["children"].ToString();

            searchHotel.SearchHotelDetails(location, hotel, roomType, noOfRooms, checkIn, checkOut, adults, children);

            string actualText = CorePage.driver.FindElement(By.Id("location_span")).Text;
            Assert.AreEqual("Please Select a Location", actualText);

            Thread.Sleep(2000);
        }

    }
}
