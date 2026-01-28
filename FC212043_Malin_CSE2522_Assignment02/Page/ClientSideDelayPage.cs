using OpenQA.Selenium;

namespace CSE2522_Assignment02.Page
{
    public class ClientSideDelayPage
    {
        private IWebDriver driver;

        public ClientSideDelayPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Page elements
        private IWebElement TriggerButton =>
            driver.FindElement(By.Id("ajaxButton"));

        private IWebElement ResultText =>
            driver.FindElement(By.ClassName("bg-success"));

        // Page actions
        public void ClickButton()
        {
            TriggerButton.Click();
        }

        public string GetResultText()
        {
            return ResultText.Text;
        }
    }
}
