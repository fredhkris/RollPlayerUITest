using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace RollPlayerUITest
{
    public class UnitTest1:IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private const string BaseUrl = "https://kind-mud-04cf5a800.4.azurestaticapps.net/"; // Replace with your application's URL
        public UnitTest1()
        {
            _driver = new ChromeDriver();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        public void Dispose() 
        {
            _driver.Quit();
            _driver.Dispose();
        }

        [Fact]
        public void TestCreateNewGame()
        {
            // Navigate to the application
            _driver.Navigate().GoToUrl(BaseUrl);
            //Assert that the page title is correct
            Assert.Equal("Roll Player", _driver.Title);
            Assert.Equal("Velkommen til RollPlay", _driver.FindElement(By.TagName("h1")).Text);

            IWebElement addButton = _driver.FindElement(By.ClassName("lobby-cta"));
            Thread.Sleep(1000);
            addButton.Click();
            Thread.Sleep(1000);

            Assert.Equal("Opret nyt spil", _driver.FindElement(By.TagName("h2")).Text);
            IWebElement addButton2= _driver.FindElement(By.ClassName("create-submit"));
            Thread.Sleep(1000);
            addButton2.Click();
            Thread.Sleep(1000);

            Assert.Equal("Spillet er i gang", _driver.FindElement(By.TagName("footer")).Text);
            Thread.Sleep(1000);
        }
    }
}
