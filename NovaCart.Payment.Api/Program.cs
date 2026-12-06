var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();



var app = builder.Build();

// Configure the HTTP request pipeline.


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Temporary health endpoint to verify that the
// Payment Microservice is running and responding.
//
// Direct URL:
// GET https://localhost:7288/api/payment/health
//
// Gateway URL:
// GET https://localhost:7235/api/payment/health
//
// This endpoint will later be replaced with a proper
// ASP.NET Core health-check implementation.
app.MapGet("/api/payment/health", () =>
{
    return Results.Ok(new
    {
        Service = "NovaCart.Payment.Api",
        Status = "Healthy",
        Message = "Payment Microservice is running successfully."
    });
});


app.Run();
