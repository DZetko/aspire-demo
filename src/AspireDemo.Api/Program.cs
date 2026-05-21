using AspireDemo.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddSqlServerDbContext<AppDbContext>("appdb");

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseCors();
app.MapDefaultEndpoints();

var mainEnv = app.Configuration["MAIN_ENV"] ?? "dev";

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Greetings.Any())
    {
        db.Greetings.AddRange(SeedFor(mainEnv));
        db.SaveChanges();
    }
}

app.MapGet("/greetings", async (AppDbContext db) =>
{
    var items = await db.Greetings.OrderBy(g => g.Id).ToListAsync();
    return Results.Ok(new { env = mainEnv, items });
});

app.Run();

static Greeting[] SeedFor(string env) => env switch
{
    "stage" =>
    [
        new() { Value = "Staging hello #1" },
        new() { Value = "Staging environment online" },
        new() { Value = "This row only exists in stage" },
    ],
    _ =>
    [
        new() { Value = "Dev hello #1" },
        new() { Value = "Dev environment online" },
        new() { Value = "This row only exists in dev" },
    ],
};
