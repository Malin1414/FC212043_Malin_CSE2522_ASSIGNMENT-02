using NUnit.Framework;
using CSE2522_Assignment02.Base;
using CSE2522_Assignment02.Page;

namespace CSE2522_Assignment02.Test
{
    [TestFixture]
    public class SampleAppTests : TestBase
    {
        [TestCase(TestName = "Sample App - Login with valid credentials")]
        public void LoginWithValidCredentials()
        {
            // Navigate to Sample App
            driver.Navigate().GoToUrl("https://www.uitestingplayground.com/sampleapp");

            SampleAppPage page = new SampleAppPage(driver);

            // Perform login
            page.EnterUsername("user");
            page.EnterPassword("pwd");
            page.ClickLogin();

            // Assert login success
            Assert.AreEqual(
                "Welcome, user!",
                page.GetStatusMessage()
            );
        }
    }
}
