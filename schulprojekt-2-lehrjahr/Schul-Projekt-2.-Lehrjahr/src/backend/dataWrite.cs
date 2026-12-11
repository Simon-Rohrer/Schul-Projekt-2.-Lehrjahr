using System;
using MySql.Data.MySqlClient;

namespace Restaurant
{
    // Neues Gericht speichern
    internal class DataWrite
    {
        public DataWrite(MySqlConnection con, string name, decimal preis, bool vegetarisch)
        {
            string cmdString = "INSERT INTO Speisekarte (name, preis, vegetarisch) VALUES (@name, @preis, @vegetarisch)";
            MySqlCommand cmd = new MySqlCommand(cmdString, con);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@preis", preis);
            cmd.Parameters.AddWithValue("@vegetarisch", vegetarisch);
            cmd.ExecuteNonQuery();
        }
    }

    // Eine Zeile der Bestellübersicht (geht ans Frontend)
    public record Bestellposition(int Id, string Name, decimal Preis, int Menge);

    // Gericht in die offene Bestellung legen (gleiches Gericht: Menge + 1)
    internal class DataBestellungAdd
    {
        public DataBestellungAdd(MySqlConnection con, int speiseId)
        {
            // Offene Bestellung = die neueste. Gibt es keine, wird eine angelegt.
            object? vorhanden = new MySqlCommand("SELECT MAX(bestellid) FROM Bestellung", con).ExecuteScalar();
            long bestellId;
            if (vorhanden == null || vorhanden == DBNull.Value)
            {
                MySqlCommand bestellCmd = new MySqlCommand("INSERT INTO Bestellung () VALUES ()", con);
                bestellCmd.ExecuteNonQuery();
                bestellId = bestellCmd.LastInsertedId;
            }
            else
            {
                bestellId = Convert.ToInt64(vorhanden);
            }

            // Erst versuchen, die Menge zu erhöhen. Hat das Gericht noch keine Zeile, neu anlegen.
            MySqlCommand updateCmd = new MySqlCommand("UPDATE Bestellposition SET menge = menge + 1 WHERE bestellid = @bestellid AND speiseid = @speiseid", con);
            updateCmd.Parameters.AddWithValue("@bestellid", bestellId);
            updateCmd.Parameters.AddWithValue("@speiseid", speiseId);
            if (updateCmd.ExecuteNonQuery() == 0)
            {
                MySqlCommand insertCmd = new MySqlCommand("INSERT INTO Bestellposition (bestellid, speiseid, menge) VALUES (@bestellid, @speiseid, 1)", con);
                insertCmd.Parameters.AddWithValue("@bestellid", bestellId);
                insertCmd.Parameters.AddWithValue("@speiseid", speiseId);
                insertCmd.ExecuteNonQuery();
            }
        }
    }

    // Gericht aus der Bestellung löschen
    internal class DataBestellungDelete
    {
        public DataBestellungDelete(MySqlConnection con, int speiseId)
        {
            string cmdString = "DELETE FROM Bestellposition WHERE speiseid = @speiseid AND bestellid = (SELECT MAX(bestellid) FROM Bestellung)";
            MySqlCommand cmd = new MySqlCommand(cmdString, con);
            cmd.Parameters.AddWithValue("@speiseid", speiseId);
            cmd.ExecuteNonQuery();
        }
    }

    // Gericht ändern
    internal class DataUpdate
    {
        public DataUpdate(MySqlConnection con, int id, string name, decimal preis, bool vegetarisch)
        {
            string cmdString = "UPDATE Speisekarte SET name = @name, preis = @preis, vegetarisch = @vegetarisch WHERE speiseid = @id";
            MySqlCommand cmd = new MySqlCommand(cmdString, con);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@preis", preis);
            cmd.Parameters.AddWithValue("@vegetarisch", vegetarisch);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    // Gericht löschen (erst seine Bestellpositionen, sonst blockiert der Fremdschlüssel)
    internal class DataDelete
    {
        public DataDelete(MySqlConnection con, int id)
        {
            string cmdString = "DELETE FROM Bestellposition WHERE speiseid = @id; DELETE FROM Speisekarte WHERE speiseid = @id";
            MySqlCommand cmd = new MySqlCommand(cmdString, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
