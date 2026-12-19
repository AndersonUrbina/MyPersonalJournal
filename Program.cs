using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MyPersonalJournal.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin");
});

builder.Services.AddDbContext<JournalDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("JournalDatabase")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "MyPersonalJournal.Auth";
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Create the database on first run.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// A small file logger for incoming requests.
var logFolder = Path.Combine(app.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(logFolder);
var logFile = Path.Combine(logFolder, "requests.log");
var logLock = new object();

app.Use(async (context, next) =>
{
    var started = DateTime.UtcNow;
    try
    {
        await next();
    }
    finally
    {
        var line = $"{started:O} {context.Request.Method} {context.Request.Path} {context.Response.StatusCode}{Environment.NewLine}";
        lock (logLock)
        {
            File.AppendAllText(logFile, line);
        }
    }
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Journal}/{action=Index}/{id?}");

app.MapRazorPages();

app.MapGet("/health", (IWebHostEnvironment environment) => Results.Json(new
{
    status = "Healthy",
    version = typeof(Program).Assembly.GetName().Version?.ToString() ?? "1.0.0",
    application = environment.ApplicationName
}));

app.Run();
