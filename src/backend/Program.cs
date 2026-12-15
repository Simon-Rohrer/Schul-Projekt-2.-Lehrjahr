using MySql.Data.MySqlClient;
using Restaurant;

class Program
{
    static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // CORS erlauben, damit das Frontend anfragen darf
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

        // Alle Gerichte lesen
        app.MapGet("/api/essen", () =>
        {
            using MySqlConnection connection = new DataConnect().GetConnection();
            List<Gericht> liste = new DataRead().GetAlleGerichte(connection);
            return Results.Ok(liste);
        });

        // Neues Gericht speichern
        app.MapPost("/api/essen", (Gericht gericht) =>
        {
            using MySqlConnection connection = new DataConnect().GetConnection();
            new DataWrite(connection, gericht.Name, gericht.Preis, gericht.Vegetarisch);
            return Results.Ok();
        });

        // Gericht ändern
        app.MapPut("/api/essen/{id}", (int id, Gericht gericht) =>
        {
            using MySqlConnection connection = new DataConnect().GetConnection();
            new DataUpdate(connection, id, gericht.Name, gericht.Preis, gericht.Vegetarisch);
            return Results.Ok();
        });

        // Gericht löschen
        app.MapDelete("/api/essen/{id}", (int id) =>
        {
            using MySqlConnection connection = new DataConnect().GetConnection();
            new DataDelete(connection, id);
            return Results.Ok();
        });

        // Offene Bestellung lesen
        app.MapGet("/api/bestellung", () =>
        {
            using MySqlConnection connection = new DataConnect().GetConnection();
            return Results.Ok(new DataRead().GetBestellung(connection));
        });

        // Gericht zur Bestellung hinzufügen
        app.MapPost("/api/bestellung/{speiseId}", (int speiseId) =>
        {
            using MySqlConnection connection = new DataConnect().GetConnection();
            new DataBestellungAdd(connection, speiseId);
            return Results.Ok();
        });

        // Gericht aus der Bestellung löschen
        app.MapDelete("/api/bestellung/{speiseId}", (int speiseId) =>
        {
            using MySqlConnection connection = new DataConnect().GetConnection();
            new DataBestellungDelete(connection, speiseId);
            return Results.Ok();
        });

        app.Run("http://localhost:5055");
    }
}
