namespace Restaurant
{
    public class Gericht
    {
        public int id { get; set; }
        public string name { get; set; }
        public decimal preis { get; set; }
        public bool vegetarisch { get; set; }

        public Gericht(int id, string name, decimal preis, bool vegetarisch)
        {
            this.id = id;
            this.name = name;
            this.preis = preis;
            this.vegetarisch = vegetarisch;
        }
    }
}
