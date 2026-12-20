using CampusVenueReservation.Data;
using CampusVenueReservation.Services;

var builder = WebApplication.CreateBuilder(args);

// The course spec requires http://localhost:5000, so pin it instead of
// relying on the random development port.
builder.WebHost.UseUrls("http://localhost:5000");
builder.Services.AddControllers();
builder.Services.AddScoped<OrganizationRepository>();
builder.Services.AddScoped<OrganizationService>();
builder.Services.AddScoped<VenueRepository>();
builder.Services.AddScoped<VenueService>();
builder.Services.AddScoped<EventBookingRepository>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<EquipmentRequestRepository>();
builder.Services.AddScoped<EquipmentRequestService>();

var app = builder.Build();

try
{
    // Create and seed the SQLite database before the first request can arrive.
    DatabaseHelper.InitializeDatabase();
    app.Logger.LogInformation("SQLite database ready at {DatabasePath}", DatabaseHelper.DatabasePath);
}
catch (Exception ex)
{
    app.Logger.LogCritical(ex, "Could not initialize the database.");
    throw;
}

// index.html is served at "/" and assets come from wwwroot.
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
