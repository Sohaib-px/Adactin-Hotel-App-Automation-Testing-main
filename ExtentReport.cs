using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace MuhammadAreebIqbal_SP22_BSCS_0037_AdactinAutomation
{
    public class ExtentReport

    {
        public static ExtentReports extentReports;

        public static ExtentTest exParentTest;

        public static ExtentTest exChildTest;

        public static string dirpath;

        public static void CreateReport(string dirpath)
        {
            extentReports = new ExtentReports();
            var sparkReporter = new ExtentSparkReporter(@dirpath);
            extentReports.AttachReporter(sparkReporter);
        }
    }
}
