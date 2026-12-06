var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


var app = builder.Build();

// Configure the HTTP request pipeline.


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Temporary health endpoint to verify that the
// User Microservice is running and responding.
//
// Direct URL:
// GET https://localhost:7264/api/user/health
//
// Gateway URL:
// GET https://localhost:7235/api/user/health
//
// This will later be replaced with a proper
// ASP.NET Core health-check implementation.
app.MapGet("/api/user/health", () =>
{
    return Results.Ok(new
    {
        Service = "NovaCart.User.Api",
        Status = "Healthy",
        Message = "User Microservice is running successfully."
    });
});


app.Run();
