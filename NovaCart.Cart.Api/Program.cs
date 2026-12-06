var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Temporary health endpoint to verify that the
// Cart Microservice is running and responding.
//
// Direct URL:
// GET https://localhost:7148/api/cart/health
//
// Gateway URL:
// GET https://localhost:7235/api/cart/health
//
// This endpoint will later be replaced with a proper
// ASP.NET Core health-check implementation.
app.MapGet("/api/cart/health", () =>
{
    return Results.Ok(new
    {
        Service = "NovaCart.Cart.Api",
        Status = "Healthy",
        Message = "Cart Microservice is running successfully."
    });
});


app.Run();
