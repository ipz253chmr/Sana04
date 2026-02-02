namespace Sana04
{
    public class Currency
    {
        protected string name;
        protected double exRate;

        public string Name { get { return name; } set { name = value; } }
        public double ExRate { get { return exRate; } set { exRate = value; } }

        public Currency()
        {
            name = "USD"; exRate = 38.5;
        }

        public Currency(string name, double exRate)
        {
            this.name = name; this.exRate = exRate;
        }

        public Currency(string name)
        {
            this.name = name; exRate = 1.0;
        }

        public Currency(Currency other)
        {
            name = other.name; exRate = other.exRate;
        }
    }
}