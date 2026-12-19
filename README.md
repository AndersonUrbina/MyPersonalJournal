# MyPersonalJournal

A simple personal journal app built with ASP.NET Core MVC and SQLite. It lets users write, save, edit, and delete journal entries, with the option to upload images.

## Features 

- Create, edit, view, and delete journal entries.
- Upload JPG and PNG images (under 2 MB).
- Login and protected pages.
- Simple and easy-to-use interface.
- SQLite database.
- Basic API and health check endpoint.

## Tech Stack

- C# / ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQLite
- HTML / CSS / Razor

## How to Run

1. Open `MyPersonalJournal.sln` in Visual Studio.
2. Restore NuGet packages.
3. Build the solution.
4. Press **F5** to run the app.
5. The SQLite database is created automatically.

## Demo Login

- **Username:** `admin`
- **Password:** `Journal123!`

## Image Uploads

- JPG, JPEG, and PNG formats only.
- Images must be smaller than 2 MB.
- Uploaded images are stored in `wwwroot/uploads/`.

## Screenshots
<img src="screenshots/main-page.png" alt="Main page">   

Built as a personal project to practice ASP.NET Core, C#, database management, authentication, and file uploads.