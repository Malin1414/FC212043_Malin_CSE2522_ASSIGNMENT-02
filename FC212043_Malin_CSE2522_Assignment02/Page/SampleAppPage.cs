using OpenQA.Selenium;

namespace CSE2522_Assignment02.Page
{
    public class SampleAppPage
    {
        private IWebDriver driver;

        public SampleAppPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Page elements
        private IWebElement UsernameInput =>
            driver.FindElement(By.Name("UserName"));

        private IWebElement PasswordInput =>
            driver.FindElement(By.Name("Password"));

        private IWebElement LoginButton =>
            driver.FindElement(By.Id("login"));

        private IWebElement StatusLabel =>
            driver.FindElement(By.Id("loginstatus"));

        // Page actions
        public void EnterUsername(string username)
        {
            UsernameInput.Clear();
            UsernameInput.SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            PasswordInput.Clear();
            PasswordInput.SendKeys(password);
        }

        public void ClickLogin()
        {
            LoginButton.Click();
        }

        public string GetStatusMessage()
        {
            return StatusLabel.Text;
        }
    }
}
