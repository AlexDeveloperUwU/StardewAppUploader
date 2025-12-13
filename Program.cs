// Create the builder container that will hold all the services
using StardewUploader.Hubs;
using StardewUploader.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<StardewService>();
builder.Services.AddHostedService(provider => provider.GetRequiredService<StardewService>());

builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowAll",
        policy =>
        {
            policy
                .SetIsOriginAllowed(origin => true)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    );
});

// Build the app
var app = builder.Build();

// Add the hubs
app.MapHub<StardewHub>("/hub");

// Configure the HTTP request pipeline.
app.UseCors("AllowAll");

app.MapControllers();

// Launch the app
app.Run("http://localhost:5000");