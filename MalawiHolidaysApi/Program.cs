// Program.cs
using Microsoft.EntityFrameworkCore;
using MalawiHolidaysApi.Data;
using MalawiHolidaysApi.Models;
using MalawiHolidaysApi.Services;
using MalawiHolidaysApi.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<HolidayContext>(options =>
    options.UseSqlite("Data Source=holidays.db"));

builder.Services.AddScoped<IHolidayService, HolidayService>();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() 
    { 
        Title = "Malawi Holidays API", 
        Version = "v1",
        Description = "A reliable API for Malawian public holidays",
        Contact = new() 
        { 
            Name = "Victor Mjimapemba",
            Url = new Uri("https://github.com/Victor-M16/MalawiHolidaysApi.git")
        }
    });
});

// Add CORS for public API access
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Ensure database is created and seeded
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HolidayContext>();
    db.Database.EnsureCreated();
}

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

// API Endpoints
app.MapGet("/", () => Results.Redirect("/swagger"))
    .ExcludeFromDescription();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
    .WithName("HealthCheck")
    .WithTags("Health");

app.MapGet("/holidays/{date:datetime}", async (DateTime date, IHolidayService service) =>
{
    var result = await service.IsHolidayAsync(date);
    return Results.Ok(result);
})
.WithName("CheckHoliday")
.WithTags("Holidays")
.Produces<HolidayCheckResponse>(200)
.WithSummary("Check if a specific date is a holiday")
.WithDescription("Returns whether the given date is a public holiday in Malawi");

app.MapGet("/holidays/upcoming", async (IHolidayService service, int count = 10) =>
{
    var holidays = await service.GetUpcomingHolidaysAsync(count);
    return Results.Ok(holidays);
})
.WithName("GetUpcomingHolidays")
.WithTags("Holidays")
.WithSummary("Get upcoming holidays")
.WithDescription("Returns the next N public holidays in Malawi");

app.MapGet("/holidays/year/{year:int}", async (int year, IHolidayService service) =>
{
    if (year < 1900 || year > 2100)
    {
        return Results.BadRequest(new { error = "Year must be between 1900 and 2100" });
    }
    
    var holidays = await service.GetHolidaysByYearAsync(year);
    return Results.Ok(holidays);
})
.WithName("GetHolidaysByYear")
.WithTags("Holidays")
.WithSummary("Get all holidays for a specific year")
.WithDescription("Returns all public holidays in Malawi for the specified year");

app.MapGet("/holidays", async (IHolidayService service, string? type = null) =>
{
    HolidayType? holidayType = null;
    if (!string.IsNullOrEmpty(type))
    {
        if (Enum.TryParse<HolidayType>(type, true, out var parsed))
        {
            holidayType = parsed;
        }
        else
        {
            return Results.BadRequest(new { error = "Invalid type. Must be 'Permanent' or 'Temporary'" });
        }
    }
    
    var holidays = await service.GetAllHolidaysAsync(holidayType);
    return Results.Ok(holidays);
})
.WithName("GetAllHolidays")
.WithTags("Holidays")
.WithSummary("Get all holidays")
.WithDescription("Returns all holidays, optionally filtered by type (Permanent/Temporary)");

app.Run();

// Make the implicit Program class public for integration testing
public partial class Program { }