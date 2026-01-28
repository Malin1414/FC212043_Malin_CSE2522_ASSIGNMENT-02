using NUnit.Framework;
using OpenQA.Selenium;
using CSE2522_Assignment02.Base;
using CSE2522_Assignment02.Page;

namespace CSE2522_Assignment02.Test
{
    [TestFixture]
    public class AlertsTests : TestBase
    {
        [TestCase(TestName = "Alerts - Alert message should appear")]
        public void AlertMessageShouldAppear()
        {
            driver.Navigate().GoToUrl("https://www.uitestingplayground.com/alerts");

            AlertsPage page = new AlertsPage(driver);
            page.ClickAlertButton();

            IAlert alert = driver.SwitchTo().Alert();
            string alertText = alert.Text;
            alert.Accept();

            Assert.AreEqual(
                "Today is a working day.\r\nOr less likely a holiday.",
                alertText
            );
        }
    }
}
