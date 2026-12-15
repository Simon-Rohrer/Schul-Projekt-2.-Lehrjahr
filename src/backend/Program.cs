using MySql.Data.MySqlClient;
using Restaurant;

class Program
{
    static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        WebApplication app = builder.Build();
        app.UseCors();

        app.MapGet("/api/essen", () =>
        {
            using MySqlConnection connection = new Data().GetConnection();
            List<Gericht> liste = new Data().GetSpeisekarte(connection);
            return Results.Ok(liste);
        });

        app.MapPost("/api/essen", (Gericht gericht) =>
        {
            using MySqlConnection connection = new Data().GetConnection();
            new Data().AddToSpeisekarte(connection, gericht.Name, gericht.Preis, gericht.Vegetarisch);
            return Results.Ok();
        });

        app.MapDelete("/api/essen/{id}", (int id) =>
        {
            using MySqlConnection connection = new Data().GetConnection();
            new Data().DeleteFromSpeisekarte(connection, id);
            return Results.Ok();
        });
        app.MapGet("/api/bestellung", () =>
        {
            using MySqlConnection connection = new Data().GetConnection();
            return Results.Ok(new Data().GetBestellung(connection));
        });

        app.MapPost("/api/bestellung/{speiseId}", (int speiseId) =>
        {
            using MySqlConnection connection = new Data().GetConnection();
            new Data().AddToBestellung(connection, speiseId);
            return Results.Ok();
        });

        app.MapDelete("/api/bestellung/{speiseId}", (int speiseId) =>
        {
            using MySqlConnection connection = new Data().GetConnection();
            new Data().DeleteFromBestellung(connection, speiseId);
            return Results.Ok();
        });

        app.Run("http://localhost:5055");
    }
}
