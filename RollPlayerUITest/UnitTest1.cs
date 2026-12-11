using System.Net.Http.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace RollPlayerUITest
{
    public class UnitTest1 : IDisposable
    {
        private static readonly string BaseUrl =
            Environment.GetEnvironmentVariable("ROLLPLAY_BASE_URL") ?? "https://kind-mud-04cf5a800.4.azurestaticapps.net/";

        private static readonly string ApiUrl =
            Environment.GetEnvironmentVariable("ROLLPLAY_API_URL") ?? "https://rollplayrest20261130125904-azhvbth8edc9avbt.norwayeast-01.azurewebsites.net/";

        private static readonly HttpClient Api = new() { BaseAddress = new Uri(ApiUrl) };

        private const string TestPassword = "uitest-adgangskode";

        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public UnitTest1()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Size = new System.Drawing.Size(1280, 1000);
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
            string friend = RegisterUser();
            LogIn(RegisterUser());
            _driver.Navigate().GoToUrl(BaseUrl);

            IWebElement addButton = _wait.Until(driver => driver.FindElement(By.ClassName("lobby-cta")));
            addButton.Click();

            Assert.Equal("Opret nyt spil", _wait.Until(driver => driver.FindElement(By.TagName("h2"))).Text);
            AddPlayer(friend);

            ClickCreate();

            _wait.Until(driver => driver.Url.Contains("/games/") && driver.Url != BaseUrl);
            Assert.StartsWith(BaseUrl + "games/", _driver.Url);
        }

        [Fact]
        public void TestIsPlayers1Turn()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "games/91?endCondition=target-score&targetScore=50");
            IWebElement turn = _wait.Until(driver => driver.FindElement(By.XPath("//*[normalize-space()='Tur: Spiller 1']")));
            Assert.Equal("Tur: Spiller 1", turn.Text);
        }

        [Fact]
        public void TestChooseDiceSides()
        {
            string friend = RegisterUser();
            LogIn(RegisterUser());
            _driver.Navigate().GoToUrl(BaseUrl);

            _wait.Until(driver =>
                driver.FindElement(By.ClassName("lobby-cta"))).Click();

            _wait.Until(driver =>
                driver.FindElement(By.TagName("h2")));

            IWebElement diceSidesSelect = _wait.Until(driver =>
                driver.FindElement(By.Id("dice-sides")));

            AddPlayer(friend);

            var diceSides = new SelectElement(diceSidesSelect);
            diceSides.SelectByValue("20");

            Assert.Equal("20", diceSides.SelectedOption.GetAttribute("value"));

            ClickCreate();

            _wait.Until(driver =>
                driver.Url.Contains("/games/") && driver.Url != BaseUrl);
            Assert.StartsWith(BaseUrl + "games/", _driver.Url);

            IWebElement diceType = _wait.Until(driver =>
                driver.FindElement(By.Id("dice-type")));
            Assert.Contains("20", diceType.Text, StringComparison.OrdinalIgnoreCase);

        }

        [Fact]
        public void TestCreateGameRequiresLogin()
        {
            _driver.Navigate().GoToUrl(BaseUrl);

            _wait.Until(driver => driver.FindElement(By.Id("lobby-login-link")));
            Assert.Empty(_driver.FindElements(By.ClassName("lobby-cta")));

            _driver.Navigate().GoToUrl(BaseUrl + "games/new");

            _wait.Until(driver => driver.Url.Contains("/login"));
            Assert.Equal("Log ind", _wait.Until(driver => driver.FindElement(By.TagName("h2"))).Text);
        }

        [Fact]
        public void TestCreateGameWithoutPlayerShowsError()
        {
            LogIn(RegisterUser());
            _driver.Navigate().GoToUrl(BaseUrl + "games/new");

            _wait.Until(driver => driver.FindElement(By.Id("player-select")));
            ClickCreate();

            IWebElement error = _wait.Until(driver => driver.FindElement(By.Id("create-error")));
            Assert.Equal("Tilføj mindst én medspiller.", error.Text);
            Assert.EndsWith("/games/new", _driver.Url);
        }

        [Fact]
        public void TestPlayerPickerStopsAtFourPlayers()
        {
            string[] friends = [RegisterUser(), RegisterUser(), RegisterUser()];
            LogIn(RegisterUser());
            _driver.Navigate().GoToUrl(BaseUrl + "games/new");

            foreach (string friend in friends)
            {
                AddPlayer(friend);
            }

            _wait.Until(driver => driver.FindElement(By.Id("players-full")));
            Assert.Empty(_driver.FindElements(By.Id("player-select")));
            Assert.Equal(4, _driver.FindElements(By.CssSelector("#selected-players li")).Count);
        }

        [Fact]
        public void TestGameRoomShowsChosenPlayers()
        {
            string friend = RegisterUser();
            string creator = RegisterUser();
            LogIn(creator);
            _driver.Navigate().GoToUrl(BaseUrl + "games/new");

            AddPlayer(friend);
            ClickCreate();

            IWebElement turn = _wait.Until(driver => driver.FindElement(By.XPath($"//*[normalize-space()='Tur: {creator}']")));
            Assert.Equal($"Tur: {creator}", turn.Text);
            string scores = _wait.Until(driver => driver.FindElement(By.ClassName("player-score"))).FindElement(By.XPath("..")).Text;
            Assert.Contains(creator, scores);
            Assert.Contains(friend, scores);
        }

        [Fact]
        public void TestProfileNeedsLoginAndShowsNewUserWithoutGames()
        {
            string username = RegisterUser();

            _driver.Navigate().GoToUrl(BaseUrl + "profile");
            _wait.Until(driver => driver.Url.Contains("/login"));
            _driver.FindElement(By.Id("login-username")).SendKeys(username);
            _driver.FindElement(By.Id("login-password")).SendKeys(TestPassword);
            _driver.FindElement(By.Id("login-submit")).Click();

            _wait.Until(driver => driver.Url.EndsWith("/profile"));
            Assert.Equal(username, _wait.Until(driver => driver.FindElement(By.Id("profile-username"))).Text);
            Assert.Equal("0", _driver.FindElement(By.Id("stat-played")).Text);
            Assert.Contains("ingen afsluttede spil", _wait.Until(driver => driver.FindElement(By.Id("history-empty"))).Text);
        }

        [Fact]
        public void TestFinishedGameShowsInProfileHistory()
        {
            string friend = RegisterUser();
            string creator = RegisterUser();
            LogIn(creator);
            _driver.Navigate().GoToUrl(BaseUrl + "games/new");

            AddPlayer(friend);
            new SelectElement(_driver.FindElement(By.Id("dice-sides"))).SelectByValue("6");
            IWebElement targetScore = _driver.FindElement(By.Id("end-condition-value"));
            targetScore.Clear();
            targetScore.SendKeys("1");
            ClickCreate();

            _wait.Until(driver => driver.Url.Contains("/games/") && !driver.Url.Contains("/games/new"));
            int gameId = int.Parse(new Uri(_driver.Url).Segments.Last());
            PostRoll(gameId, playerNumber: 1, value: 6);
            PostRoll(gameId, playerNumber: 2, value: 2);

            _wait.Until(driver => driver.FindElement(By.Id("result-saved")));
            _driver.FindElement(By.Id("profile-link")).Click();

            _wait.Until(driver => driver.Url.EndsWith("/profile"));
            IWebElement row = _wait.Until(driver => driver.FindElement(By.ClassName("history-row")));
            Assert.Contains("Vundet", row.Text);
            Assert.Contains(friend, row.Text);
            Assert.Contains(gameId.ToString(), row.Text);
            Assert.Equal("1", _driver.FindElement(By.Id("stat-won")).Text);
        }

        private static void PostRoll(int gameId, int playerNumber, int value)
        {
            var response = Api.PostAsJsonAsync("api/DiceRoll", new { diceGameId = gameId, playerNumber, value }).Result;
            response.EnsureSuccessStatusCode();
        }

        private string RegisterUser()
        {
            string username = "uitest-" + Guid.NewGuid().ToString("N")[..10];
            _driver.Navigate().GoToUrl(BaseUrl + "register");

            _wait.Until(driver => driver.FindElement(By.Id("register-username"))).SendKeys(username);
            _driver.FindElement(By.Id("register-password")).SendKeys(TestPassword);
            _driver.FindElement(By.Id("register-submit")).Click();

            _wait.Until(driver => driver.FindElement(By.Id("register-success")));
            return username;
        }

        private void LogIn(string username)
        {
            _driver.Navigate().GoToUrl(BaseUrl + "login");

            _wait.Until(driver => driver.FindElement(By.Id("login-username"))).SendKeys(username);
            _driver.FindElement(By.Id("login-password")).SendKeys(TestPassword);
            _driver.FindElement(By.Id("login-submit")).Click();

            _wait.Until(driver => driver.FindElement(By.Id("session-username")).Text == username);
        }

        private void AddPlayer(string username)
        {
            IWebElement playerSelect = _wait.Until(driver => driver.FindElement(By.Id("player-select")));
            new SelectElement(playerSelect).SelectByText(username);
            _driver.FindElement(By.Id("add-player")).Click();

            _wait.Until(driver => driver.FindElement(By.Id("selected-players")).Text.Contains(username));
        }

        private void ClickCreate()
        {
            IWebElement createButton = _wait.Until(driver =>
            {
                IWebElement button = driver.FindElement(By.ClassName("create-submit"));
                return button.Displayed && button.Enabled ? button : null;
            });
            var js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("arguments[0].scrollIntoView({ block: 'center', inline: 'nearest' });", createButton);

            try
            {
                createButton.Click();
            }
            catch (ElementClickInterceptedException)
            {
                js.ExecuteScript("arguments[0].click();", createButton);
            }
        }

    }
}
