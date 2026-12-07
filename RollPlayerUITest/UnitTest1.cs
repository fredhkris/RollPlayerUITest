using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace RollPlayerUITest
{
    public class UnitTest1 : IDisposable
    {
        private const string BaseUrl = "https://kind-mud-04cf5a800.4.azurestaticapps.net/";

        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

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
        public void TestIsRightPage()
        {
            _driver.Navigate().GoToUrl(BaseUrl);

            Assert.Equal("Roll Player", _driver.Title);
            Assert.Equal("Velkommen til RollPlay", _wait.Until(driver => driver.FindElement(By.TagName("h1"))).Text);
        }

        [Fact]
        public void TestCreateNewGame()
        {
            // Navigate to the application
            _driver.Navigate().GoToUrl(BaseUrl);

            IWebElement addButton = _driver.FindElement(By.ClassName("lobby-cta"));
            addButton.Click();

            Assert.Equal("Opret nyt spil", _driver.FindElement(By.TagName("h2")).Text);

            IWebElement addButton2 = _driver.FindElement(By.ClassName("create-submit"));
            addButton2.Click();

            _wait.Until(driver => driver.Url.Contains("/games/") && driver.Url != BaseUrl);
            IWebElement status = _wait.Until(driver => driver.FindElement(By.XPath("//*[normalize-space()='Spillet er i gang']")));
            Assert.Equal("Spillet er i gang", status.Text);
        }

        [Fact]
        public void TestIsPlayers1Turn()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "games/91?endCondition=target-score&targetScore=50");
            IWebElement turn = _wait.Until(driver => driver.FindElement(By.XPath("//*[normalize-space()='Tur: Spiller 1']")));
            Assert.Equal("Tur: Spiller 1", turn.Text);
        }

    }
}
