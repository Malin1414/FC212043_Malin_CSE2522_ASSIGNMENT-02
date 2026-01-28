using NUnit.Framework;
using CSE2522_Assignment02.Base;
using CSE2522_Assignment02.Page;

namespace CSE2522_Assignment02.Test
{
    [TestFixture]
    public class TextInputTest : TestBase
    {
        [TestCase(TestName = "Text Input - Button text should update")]
        public void ButtonTextShouldUpdate()
        {
            driver.Navigate().GoToUrl("https://www.uitestingplayground.com/textinput");

            TextInputPage page = new TextInputPage(driver);
            string expectedText = "Hello";

            page.EnterText(expectedText);
            page.ClickButton();

            Assert.AreEqual(expectedText, page.GetButtonText());
        }
    }
}
