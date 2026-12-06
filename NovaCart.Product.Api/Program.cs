var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Temporary health endpoint to verify that the
// Product Microservice is running and responding.
//
// Direct URL:
// GET https://localhost:7176/api/product/health
//
// Gateway URL:
// GET https://localhost:7235/api/product/health
//
// This endpoint will later be replaced with a proper
// ASP.NET Core health-check implementation.
app.MapGet("/api/product/health", () =>
{
    return Results.Ok(new
    {
        Service = "NovaCart.Product.Api",
        Status = "Healthy",
        Message = "Product Microservice is running successfully."
    });
});


app.Run();
