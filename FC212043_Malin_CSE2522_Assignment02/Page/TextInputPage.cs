using OpenQA.Selenium;

namespace CSE2522_Assignment02.Page
{
    public class TextInputPage
    {
        private IWebDriver driver;

        public TextInputPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Locate elements
        private IWebElement InputBox => driver.FindElement(By.Id("newButtonName"));
        private IWebElement Button => driver.FindElement(By.Id("updatingButton"));

        // Page actions
        public void EnterText(string text)
        {
            InputBox.Clear();
            InputBox.SendKeys(text);
        }

        public void ClickButton()
        {
            Button.Click();
        }

        public string GetButtonText()
        {
            return Button.Text;
        }
    }
}
