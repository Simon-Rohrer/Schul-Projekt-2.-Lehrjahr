using MySql.Data.MySqlClient;

namespace Restaurant
{
    internal class Data
    {
        public MySqlConnection GetConnection()
        {
            string connectionString = "Server=127.0.0.1;Port=3306;Database=Restaurant;Uid=root;Pwd=;";
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            return connection;
        }

        public List<Gericht> GetSpeisekarte(MySqlConnection connection)
        {
            List<Gericht> gericht = new List<Gericht>();
            string sqlCommand = "SELECT speiseid, name, preis, vegetarisch FROM Speisekarte";

            MySqlCommand cmd = new MySqlCommand(sqlCommand, connection);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                gericht.Add(new Gericht(
                    Convert.ToInt32(reader["speiseid"]),
                    Convert.ToString(reader["name"]) ?? "",
                    Convert.ToDecimal(reader["preis"]),
                    Convert.ToBoolean(reader["vegetarisch"])
                ));
            }
            return gericht;
        }

        public void AddToSpeisekarte(MySqlConnection con, string name, decimal preis, bool vegetarisch)
        {
            string cmdString = "INSERT INTO Speisekarte (name, preis, vegetarisch) VALUES (@name, @preis, @vegetarisch)";
            MySqlCommand cmd = new MySqlCommand(cmdString, con);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@preis", preis);
            cmd.Parameters.AddWithValue("@vegetarisch", vegetarisch);
            cmd.ExecuteNonQuery();
        }

        public void DeleteFromSpeisekarte(MySqlConnection con, int id)
        {
            string cmdString = "DELETE FROM Bestellposition WHERE speiseid = @id; DELETE FROM Speisekarte WHERE speiseid = @id";
            MySqlCommand cmd = new MySqlCommand(cmdString, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public record Bestellposition(int Id, string Name, decimal Preis, int Menge);
        public List<Bestellposition> GetBestellung(MySqlConnection connection)
        {
            List<Bestellposition> positionen = new List<Bestellposition>();
            string sqlCommand = "SELECT s.speiseid, s.name, s.preis, p.menge FROM Bestellposition p " +
                                "JOIN Speisekarte s ON s.speiseid = p.speiseid " +
                                "WHERE p.bestellid = (SELECT MAX(bestellid) FROM Bestellung)";

            MySqlCommand cmd = new MySqlCommand(sqlCommand, connection);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                positionen.Add(new Bestellposition(
                    Convert.ToInt32(reader["speiseid"]),
                    Convert.ToString(reader["name"]) ?? "",
                    Convert.ToDecimal(reader["preis"]),
                    Convert.ToInt32(reader["menge"])
                ));
            }
            return positionen;
        }

        public void AddToBestellung(MySqlConnection con, int speiseId)
        {
            int bestellId = Convert.ToInt32(new MySqlCommand("SELECT bestellid FROM Bestellung ORDER BY bestellid DESC LIMIT 1", con).ExecuteScalar());
            if (bestellId == 0)
            {
                MySqlCommand bestellCmd = new MySqlCommand("INSERT INTO Bestellung () VALUES ()", con);
                bestellCmd.ExecuteNonQuery();
                bestellId = Convert.ToInt32(bestellCmd.LastInsertedId);
            }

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

        public void DeleteFromBestellung(MySqlConnection con, int speiseId)
        {
            string cmdString = "DELETE FROM Bestellposition WHERE speiseid = @speiseid AND bestellid = (SELECT MAX(bestellid) FROM Bestellung)";
            MySqlCommand cmd = new MySqlCommand(cmdString, con);
            cmd.Parameters.AddWithValue("@speiseid", speiseId);
            cmd.ExecuteNonQuery();
        }
    }
}