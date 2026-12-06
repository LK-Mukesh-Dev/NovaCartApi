var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Temporary endpoint to verify that the Identity API
// is running and reachable through the API Gateway.
//
// GET https://localhost:7214/api/identity/health
//
// This endpoint will be replaced later by a proper
// health-check implementation.
app.MapGet("/api/identity/health", () =>
{
    return Results.Ok(new
    {
        Service = "NovaCart.Identity.Api",
        Status = "Healthy",
        Message = "Identity Microservice is running successfully."
    });
});


app.Run();
