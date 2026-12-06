var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


var app = builder.Build();



app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Temporary health endpoint to verify that the
// Notification Microservice is running and responding.
//
// Direct URL:
// GET https://localhost:7087/api/notification/health
//
// Gateway URL:
// GET https://localhost:7235/api/notification/health
//
// This endpoint will later be replaced with a proper
// ASP.NET Core health-check implementation.
app.MapGet("/api/notification/health", () =>
{
    return Results.Ok(new
    {
        Service = "NovaCart.Notification.Api",
        Status = "Healthy",
        Message = "Notification Microservice is running successfully."
    });
});


app.Run();
