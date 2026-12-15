namespace Restaurant
{
    public class Bestellposition
    {
        public int id { get; set; }
        public string name { get; set; }
        public decimal preis { get; set; }
        public int menge { get; set; }

        public Bestellposition(int id, string name, decimal preis, int menge)
        {
            this.id = id;
            this.name = name;
            this.preis = preis;
            this.menge = menge;
        }
    }
}
