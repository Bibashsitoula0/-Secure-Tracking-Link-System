using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS - Allow all origins for ngrok and mobile access
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});

// Add memory cache for session management
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<TrackingApi.Services.SessionService>();
builder.Services.AddSingleton<TrackingApi.Services.PhotoStorageService>();
builder.Services.AddSingleton<TrackingApi.Services.LocationStorageService>();
builder.Services.AddSingleton<TrackingApi.Services.AudioStorageService>();

// Add HttpClient for reverse geocoding
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");

// Force HTTPS only in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Serve static files from Choths folder
string clothsPath = Path.Combine(Directory.GetCurrentDirectory(), "Choths");
if (Directory.Exists(clothsPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(clothsPath),
        RequestPath = "/Choths"
    });
}

// Serve static files from Frontend directory
string frontendPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "Frontend");
if (Directory.Exists(frontendPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(frontendPath),
        RequestPath = ""
    });
}

app.UseAuthorization();

// Map API controllers
app.MapControllers();

// Serve index.html for root path
app.MapFallbackToFile("dashboard.html");

app.Run();
