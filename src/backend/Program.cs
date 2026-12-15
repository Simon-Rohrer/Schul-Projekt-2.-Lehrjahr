using Microsoft.AspNetCore.Cors.Infrastructure;
using Restaurant;

class Program
{
    static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.AddCors(CorsEinstellen);

        WebApplication app = builder.Build();
        app.UseCors();

        Data data = new Data();
        app.MapGet("/api/essen", data.GetSpeisekarte);
        app.MapPost("/api/essen", data.AddToSpeisekarte);
        app.MapDelete("/api/essen/{id}", data.DeleteFromSpeisekarte);
        app.MapGet("/api/bestellung", data.GetBestellung);
        app.MapPost("/api/bestellung/{speiseId}", data.AddToBestellung);
        app.MapDelete("/api/bestellung/{speiseId}", data.DeleteFromBestellung);

        app.Run("http://localhost:5055");
    }

    // CORS erlauben, damit das Frontend (index.html) das Backend aufrufen darf
    static void CorsEinstellen(CorsOptions options)
    {
        options.AddDefaultPolicy(PolicyEinstellen);
    }

    static void PolicyEinstellen(CorsPolicyBuilder policy)
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    }
}
