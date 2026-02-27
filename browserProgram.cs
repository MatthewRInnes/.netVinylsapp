// browserProgram.cs – show vinyl records in a web browser instead of the terminal.
// This is an example for an ASP.NET Core *web* project. You would normally put this
// into Program.cs of a project created with "dotnet new web" (not the console app).
// The main ideas to notice are commented next to each block: what changed and why.

using Microsoft.EntityFrameworkCore;          // NEW: needed so the web app can use VinylDatabase via dependency injection.
using VinylDetails;                          // SAME NAMESPACE: re‑use your existing Vinyl entity and VinylDatabase context.

// BUILD THE WEB APP INSTEAD OF A CONSOLE MENU
// In the console version, Program.cs had a while(true) loop and printed to the terminal.
// Here we build a small web server so you can visit it in the browser.
var builder = WebApplication.CreateBuilder(args);       // NEW: start configuring a web application.

// REGISTER THE DATABASE CONTEXT ONCE FOR THE WHOLE APP
// In the console version you did `using (var db = new VinylDatabase())` inside each method.
// Here we tell the web app how to create VinylDatabase, so it can be given to request handlers.
builder.Services.AddDbContext<VinylDatabase>();         // NEW: makes VinylDatabase available to the web request handlers.

var app = builder.Build();                              // NEW: finish building the web app.

// DEFINE A WEB ADDRESS THAT SHOWS THE VINYL LIST
// In the console version, ReadAllVinyls() wrote lines with Console.WriteLine.
// Here we define a URL (/vinyls) that returns the list as JSON for the browser.
app.MapGet("/vinyls", (VinylDatabase db) =>             // NEW: browser calls GET /vinyls, we receive a VinylDatabase automatically.
{
    // This is the same LINQ query as in ReadAllVinyls, but we RETURN the list
    // instead of printing it. The web framework turns it into JSON for the browser.
    return db.Vinyl
             .OrderBy(v => v.Year)
             .ToList();                                  // SAME QUERY: get all vinyls, ordered by year.
});

// OPTIONAL: a simple home page message so you know it's running.
app.MapGet("/", () => "Vinyl browser app is running. Go to /vinyls to see the records.");  // NEW: small text at the root URL.

// START LISTENING FOR BROWSER REQUESTS
// In the console version, the program finished when you chose "Exit" from the menu.
// Here the app keeps running and waits for HTTP requests until you stop it.
app.Run();                                              // NEW: start the web server (e.g. on http://localhost:5000 or similar).

