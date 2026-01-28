using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using CSE2522_Assignment02.Base;
using CSE2522_Assignment02.Page;
using System;

namespace CSE2522_Assignment02.Test
{
    [TestFixture]
    public class ClientSideDelayTests : TestBase
    {
        [TestCase(TestName = "Client Side Delay - Content appears after delay")]
        public void ContentShouldAppearAfterDelay()
        {
            driver.Navigate().GoToUrl("https://www.uitestingplayground.com/clientdelay");

            ClientSideDelayPage page = new ClientSideDelayPage(driver);
            page.ClickButton();

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

            // ✅ Wait until the element EXISTS in DOM
            wait.Until(d => d.FindElements(By.ClassName("bg-success")).Count > 0);

            Assert.AreEqual(
    "Data calculated on the client side.",
    page.GetResultText()
);

        }
    }
}
