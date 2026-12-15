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

        public List<Gericht> GetSpeisekarte()
        {
            using MySqlConnection connection = GetConnection();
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

        public void AddToSpeisekarte(Gericht gericht)
        {
            using MySqlConnection con = GetConnection();
            string cmdString = "INSERT INTO Speisekarte (name, preis, vegetarisch) VALUES (@name, @preis, @vegetarisch)";
            MySqlCommand cmd = new MySqlCommand(cmdString, con);
            cmd.Parameters.AddWithValue("@name", gericht.name);
            cmd.Parameters.AddWithValue("@preis", gericht.preis);
            cmd.Parameters.AddWithValue("@vegetarisch", gericht.vegetarisch);
            cmd.ExecuteNonQuery();
        }

        public void DeleteFromSpeisekarte(int id)
        {
            using MySqlConnection con = GetConnection();
            string cmdString = "DELETE FROM Bestellposition WHERE speiseid = @id; DELETE FROM Speisekarte WHERE speiseid = @id";
            MySqlCommand cmd = new MySqlCommand(cmdString, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public record Bestellposition(int id, string name, decimal preis, int menge);
        public List<Bestellposition> GetBestellung()
        {
            using MySqlConnection connection = GetConnection();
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

        public void AddToBestellung(int speiseId)
        {
            using MySqlConnection con = GetConnection();
            MySqlCommand updateCmd = new MySqlCommand("UPDATE Bestellposition SET menge = menge + 1 WHERE speiseid = @speiseid AND bestellid = (SELECT MAX(bestellid) FROM Bestellung)", con);
            updateCmd.Parameters.AddWithValue("@speiseid", speiseId);
            if (updateCmd.ExecuteNonQuery() == 0)
            {
                MySqlCommand insertCmd = new MySqlCommand("INSERT INTO Bestellposition (bestellid, speiseid, menge) SELECT MAX(bestellid), @speiseid, 1 FROM Bestellung", con);
                insertCmd.Parameters.AddWithValue("@speiseid", speiseId);
                insertCmd.ExecuteNonQuery();
            }
        }

        public void DeleteFromBestellung(int speiseId)
        {
            using MySqlConnection con = GetConnection();
            string cmdString = "DELETE FROM Bestellposition WHERE speiseid = @speiseid AND bestellid = (SELECT MAX(bestellid) FROM Bestellung)";
            MySqlCommand cmd = new MySqlCommand(cmdString, con);
            cmd.Parameters.AddWithValue("@speiseid", speiseId);
            cmd.ExecuteNonQuery();
        }
    }
}