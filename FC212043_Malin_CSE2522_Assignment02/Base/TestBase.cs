using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;

namespace CSE2522_Assignment02.Base
{
    public class TestBase
    {
        protected IWebDriver driver;

        [SetUp]
        public void SetUp()
        {
            FirefoxOptions options = new FirefoxOptions();

            // 🔑 CRITICAL FIX: accept insecure certificates
            options.AcceptInsecureCertificates = true;

            driver = new FirefoxDriver(options);
            driver.Manage().Window.Maximize();
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
