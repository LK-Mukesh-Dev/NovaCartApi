var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Temporary health endpoint to verify that the
// Inventory Microservice is running and responding.
//
// Direct URL:
// GET https://localhost:7091/api/inventory/health
//
// Gateway URL:
// GET https://localhost:7235/api/inventory/health
//
// This endpoint will later be replaced with a proper
// ASP.NET Core health-check implementation.
app.MapGet("/api/inventory/health", () =>
{
    return Results.Ok(new
    {
        Service = "NovaCart.Inventory.Api",
        Status = "Healthy",
        Message = "Inventory Microservice is running successfully."
    });
});


app.Run();
