using CreatingCenterApp.Models;
using CreatingCenterApp.Data;
using CreatingCenterApp.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<CenterDbContext>(options =>
    options.UseSqlite(connectionString)); 

builder.Services.AddScoped<IDataService, DataService>(); 

var app = builder.Build(); 

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CenterDbContext>();
    context.Database.EnsureCreated(); 
}


app.MapGet("/", () => Results.Content(
    @"<h1 style='color: purple; font-family: Times New Roman; font-size: 48px;'>Creating Center APP is running!</h1>
    <h2>Accessible endpoints:</h2>
    <ul>
        <li>List of activities <a href='/api/clubs'>/api/clubs</a></li>
        <li>List of members <a href='/api/members'>/api/members</a></li>
        <li>App settings <a href='/api/config'>/api/config</a></li>
    </ul>",
    "text/html"));

app.MapGet("/api/clubs", async (IDataService dataService) =>
{
    var clubs = await dataService.GetAllClubsAsync();
    return Results.Json(clubs);
});


app.MapGet("/api/members", async (IDataService dataService) =>
{
    var members = await dataService.GetAllMembersAsync();
    return Results.Json(members);
});

app.MapGet("/api/config", (IConfiguration config) =>
{
    return Results.Json(new
    {
        appName = config["AppSettings:AppName"], 
        version = config["AppSettings:Version"], 
        maxItems = config.GetValue<int>("AppSettings:MaxItems") 
    });
});

app.Run();