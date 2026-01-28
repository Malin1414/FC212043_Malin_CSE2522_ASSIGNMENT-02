using OpenQA.Selenium;

namespace CSE2522_Assignment02.Page
{
    public class AlertsPage
    {
        private IWebDriver driver;

        public AlertsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Locate alert button
        private IWebElement AlertButton =>
            driver.FindElement(By.Id("alertButton"));

        // Page action
        public void ClickAlertButton()
        {
            AlertButton.Click();
        }
    }
}
