var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Temporary health endpoint to verify that the
// Order Microservice is running and responding.
//
// Direct URL:
// GET https://localhost:7045/api/order/health
//
// Gateway URL:
// GET https://localhost:7235/api/order/health
//
// This endpoint will later be replaced with a proper
// ASP.NET Core health-check implementation.
app.MapGet("/api/order/health", () =>
{
    return Results.Ok(new
    {
        Service = "NovaCart.Order.Api",
        Status = "Healthy",
        Message = "Order Microservice is running successfully."
    });
});


app.Run();
