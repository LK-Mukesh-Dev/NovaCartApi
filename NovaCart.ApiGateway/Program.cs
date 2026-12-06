// Creates a WebApplicationBuilder instance.
// This initializes the configuration required to set up
// an ASP.NET Core application.
//
// It prepares:
// 1. Dependency Injection (DI) service registration.
// 2. Configuration from appsettings.json, environment variables, etc.
// 3. Logging infrastructure.
// 4. Kestrel web server configuration.
// 5. Environment information (Development, Production, etc.).
//
// We use builder.Services to register dependencies
// before building the application.
var builder = WebApplication.CreateBuilder(args);

// Register YARP reverse proxy services.
// Routes and clusters will be loaded from configuration.
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(
        builder.Configuration.GetSection("ReverseProxy")
    );

// Builds the ASP.NET Core application using the
// services and configurations registered in the builder.
//
// This creates a WebApplication instance and finalizes
// the Dependency Injection service provider.
//
// After Build(), we can configure the HTTP middleware
// pipeline and map endpoints.
//
// Example:
// app.UseHttpsRedirection();
// app.MapReverseProxy();
var app = builder.Build();

// Redirect HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Map incoming requests to configured YARP routes.
app.MapReverseProxy();

app.Run();
