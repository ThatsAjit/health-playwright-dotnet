# CURA Healthcare UI Automation (Playwright + C#, Reqnroll BDD)

Playwright / Reqnroll / NUnit framework on .NET 8 for the public CURA Healthcare Service demo:
[katalon-demo-cura.herokuapp.com](https://katalon-demo-cura.herokuapp.com/).
Covers patient login, booking an appointment (facility, readmission, programme, visit date,
comment), the confirmation page, the appointment history and logout.

The demo account (John Doe / ThisIsNotAPassword) is printed on the app's own login page and is
kept in `appsettings.json` (`DemoUsername`, `DemoPassword`, overridable by `DEMO_USERNAME` /
`DEMO_PASSWORD`). It is not a secret.

Scenarios are written in Gherkin under `Features/`. Step definitions drive Page Objects, and a
per-scenario `ScenarioState` (Reqnroll context injection) carries state between steps. Reqnroll is
the open-source successor of SpecFlow with the same bindings and project model.

CURA keeps the login and the booked appointments in a server-side session tied to the browser cookie.
One browser is launched per test run and every scenario gets its own browser context, so each
scenario starts logged out with an empty history.

A matching Selenium + Java (Cucumber BDD) framework lives in the separate `health-selenium-java` repository.

Known app quirk: the visit date field uses a Bootstrap date picker that re-parses the text on blur and
wipes some typed dates. `AppointmentPage` sets the value without focusing the field, so the picker stays
closed and the date survives submit.

## Features and scenarios (34)

| Feature (tag) | Scenario |
|---|---|
| login (`@login`) | Make Appointment without logging in redirects to the login page |
| login | Logging in with the demo account opens the appointment form |
| login | Logging in with wrong credentials shows an error |
| login | Logout returns to the home page |
| appointment (`@appointment`) | Facility dropdown lists the three centers |
| appointment | Booking with every field set shows a matching confirmation |
| appointment | Booking with only the required date keeps the defaults |
| appointment | Visit date is required |
| appointment | Go to Homepage returns to the home page after booking |
| history (`@history`) | A fresh session has no appointment history |
| history | A booked appointment appears in the history |
| history | Several bookings are listed in order |
| navigation (`@navigation`) | A logged-in patient sees Home, History, Profile and Logout in the menu |
| navigation | A visitor sees only Home and Login in the menu |
| navigation | The profile page is still under construction |
| navigation | Going Home from the menu keeps the session, so Make Appointment shows the form instead of the login |
| navigation | A fresh appointment form has the default values |
| content (`@content`) | The home page shows the clinic's name and tagline |
| content | The footer shows the clinic's contact details |
| content | The login page shows the demo account in read-only fields |
| content | Logging in with blank credentials shows the error |
| content | A failed submit keeps the chosen facility, program and comment |
| content | Focusing the visit date opens a date picker |
| content | The confirmation explains that the appointment has been booked |
| access (`@access`) | A visitor who opens a patient page directly is sent to the home page (history.php, appointment.php) |
| access | After logging out the history page is closed again |
| access | The menu opens with the toggle and closes with its close button |
| access | The footer shows three social icons |
| access | The footer copyright names the clinic and a year |
| access | Each healthcare program is carried to the confirmation (Medicare, Medicaid, None) |
| access | Hospital readmission that is ticked and then unticked is not applied |

## Running

Requirements: .NET 8 SDK (or newer) and PowerShell 7 for the browser install.

```powershell
dotnet build
```

```powershell
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
```

```powershell
dotnet test
```

Run one feature by tag (Reqnroll maps tags to NUnit categories):

```powershell
dotnet test --filter "TestCategory=appointment"
```

| Setting | Env var | Default (appsettings.json) |
|---|---|---|
| Browser | `BROWSER` | `chromium` (`firefox`, `webkit`, or a channel such as `chrome`, `msedge`) |
| Headless | `HEADLESS` | `true` |
| Base URL | `BASE_URL` | `https://katalon-demo-cura.herokuapp.com` |
| Demo account | `DEMO_USERNAME` / `DEMO_PASSWORD` | the published demo account |
| Traces | `PW_TRACE` | `retain-on-failure` (`on`, `off`) |

Artifacts land next to the test assembly: `bin/Debug/net8.0/test-artifacts/traces/*.zip`
(open with `pwsh bin/Debug/net8.0/playwright.ps1 show-trace <file>`) and
`bin/Debug/net8.0/test-artifacts/screenshots/`.

## Continuous integration

`.github/workflows/ui-tests.yml` builds, installs Chromium and runs the scenarios headless for every push and pull request to `main`, then uploads results and traces.

## Layout

```
CuraTests.csproj
appsettings.json
reqnroll.json
GlobalUsings.cs
Features/                  login, appointment, history, navigation
Steps/                     LoginSteps, AppointmentSteps, HistorySteps, NavigationSteps
Support/Hooks.cs           browser per run, context per scenario, trace + screenshot on failure
Support/ScenarioState.cs   state shared between steps
Support/TestConfig.cs      settings with env overrides
Pages/                     BasePage, HomePage, LoginPage, AppointmentPage,
                           ConfirmationPage, HistoryPage, ProfilePage, SideMenu
```
