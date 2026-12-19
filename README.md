# MyPersonalJournal

A small ASP.NET Core MVC and Razor Pages application for keeping personal journal entries. It is intentionally simple and uses SQLite so entries remain saved after the application closes.

## Features

- Cookie-based login and logout.
- Protected journal area and Razor Pages dashboard.
- Create, view, edit, and delete journal entries.
- Optional JPG/PNG image upload (less than 2 MB).
- SQLite database (`journal.db`).
- Authenticated `GET /api/notes` endpoint.
- `/health` endpoint returning JSON status and version.
- Site name and writing-prompt feature flag in `appsettings.json`.
- Request logging to `App_Data/requests.log`.
- Form validation and keyboard-friendly controls.

## Login

The starter/demo credentials are:

- **Username:** `admin`
- **Password:** `Journal123!`

These values are in `appsettings.json`. Change them before using the application for anything beyond a local demo. This starter uses a simple configured demo login, not a user-registration or password-management system.

## Requirements

- Visual Studio 2022 (17.8 or later recommended)
- .NET 8 SDK

## Run in Visual Studio

1. Extract the ZIP file.
2. Open `MyPersonalJournal.sln` in Visual Studio. If the solution file is not present, open `MyPersonalJournal.csproj`.
3. Allow Visual Studio to restore NuGet packages.
4. Set `MyPersonalJournal` as the startup project if needed.
5. Press **F5** or choose **Debug > Start Without Debugging**.
6. Sign in using the demo credentials above.

The SQLite database is created automatically on first launch.

## Run from a terminal

Open a terminal in the project folder and run:

```bash
dotnet restore
dotnet run
```

Open the local URL printed in the terminal. Sign in with the demo credentials.

## Useful routes

| Route | Purpose |
|---|---|
| `/Account/Login` | Login |
| `/Journal` | Journal entries (login required) |
| `/Journal/Create` | Create an entry |
| `/Admin` | Razor Pages dashboard (login required) |
| `/api/notes` | JSON list of entries (login required) |
| `/health` | Application health JSON |

To call `/api/notes`, first sign in in the browser so the authentication cookie is available.

## Configuration

Edit `appsettings.json`:

- `SiteSettings:SiteName` changes the displayed site name.
- `FeatureFlags:ShowWritingPrompt` shows or hides the writing prompt on the journal page.
- `Login:Username` and `Login:Password` change the local demo credentials.

## Screenshots

Add your screenshots here after running the application. Suggested screenshots:

1. `screenshots/login.png` — login screen
2. `screenshots/journal.png` — journal entry list
3. `screenshots/editor.png` — create/edit form
4. `screenshots/dashboard.png` — admin dashboard

You can create a `screenshots` folder and add the images, then link them below:

```markdown
![Journal entries](screenshots/journal.png)
```

## Notes

- Uploaded images are stored in `wwwroot/uploads`.
- Request logs are stored in `App_Data/requests.log`.
- The SQLite database is stored in `journal.db`.
- This is a learning/demo MVP. The configured demo password is not a production-grade account system; use secure secret storage and password hashing before public deployment.
