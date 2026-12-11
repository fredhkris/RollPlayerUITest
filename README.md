# RollPlayerUITest

Selenium tests for the [RollPlay frontend](https://github.com/fredhkris/RollPlayerFrontend), written with xUnit.

## Run

Needs the .NET 10 SDK and Google Chrome. Selenium downloads a matching ChromeDriver by itself.

```bash
dotnet test
dotnet test --filter "FullyQualifiedName~TestChooseDiceSides"
```

The tests open Chrome and click through the site. Each run registers a few `uitest-…` users and creates games.

## Where the tests run

By default the tests run against **production**, so the users and games they create are real.

| Variable | Default | What it is |
| --- | --- | --- |
| `ROLLPLAY_BASE_URL` | the production frontend | The site the browser opens |
| `ROLLPLAY_API_URL` | the production API | Where tests post dice rolls and stop games, like the Pi does |

To test locally, run RollPlayREST and the frontend (see their READMEs), then:

```powershell
$env:ROLLPLAY_BASE_URL = "http://localhost:5173/"
$env:ROLLPLAY_API_URL = "http://localhost:5077/"
dotnet test
```

`TestIsPlayers1Turn` opens game 91, so that game must exist in the database you test against.
