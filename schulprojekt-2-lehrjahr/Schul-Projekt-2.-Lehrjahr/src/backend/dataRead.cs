using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace Restaurant
{
    internal class DataRead
    {
        public List<Gericht> GetAlleGerichte(MySqlConnection connection)
        {
            var gericht = new List<Gericht>();
            string sqlCommand = "SELECT speiseid, name, preis, vegetarisch FROM Speisekarte";

            var cmd = new MySqlCommand(sqlCommand, connection);
            var reader = cmd.ExecuteReader();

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

        // Positionen der offenen (neuesten) Bestellung mit Name und Preis des Gerichts
        public List<Bestellposition> GetBestellung(MySqlConnection connection)
        {
            var positionen = new List<Bestellposition>();
            string sqlCommand = "SELECT s.speiseid, s.name, s.preis, p.menge FROM Bestellposition p " +
                                "JOIN Speisekarte s ON s.speiseid = p.speiseid " +
                                "WHERE p.bestellid = (SELECT MAX(bestellid) FROM Bestellung)";

            var cmd = new MySqlCommand(sqlCommand, connection);
            using var reader = cmd.ExecuteReader();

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