using MySql.Data.MySqlClient;

namespace Restaurant
{
    internal class DataRead
    {
        public List<Gericht> GetAlleGerichte(MySqlConnection connection)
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

        public List<Bestellposition> GetBestellung(MySqlConnection connection)
        {
            List<Bestellposition> positionen = new List<Bestellposition>();
            string sqlCommand = "SELECT s.speiseid, s.name, s.preis, p.menge FROM Bestellposition p " +
                                "JOIN Speisekarte s ON s.speiseid = p.speiseid " +
                                "WHERE p.bestellid = (SELECT MAX(bestellid) FROM Bestellung)";

            MySqlCommand cmd = new MySqlCommand(sqlCommand, connection);
            using MySqlDataReader reader = cmd.ExecuteReader();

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
    }
}