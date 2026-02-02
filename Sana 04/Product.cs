namespace Sana04
{
    public class Product
    {
        protected string name;
        protected double price;
        protected Currency cost;
        protected int quantity;
        protected string producer;
        protected double weight;

        public string Name { get { return name; } set { name = value; } }
        public double Price { get { return price; } set { price = value; } }
        public Currency Cost { get { return cost; } set { cost = value; } }
        public int Quantity { get { return quantity; } set { quantity = value; } }
        public string Producer { get { return producer; } set { producer = value; } }
        public double Weight { get { return weight; } set { weight = value; } }

        public Product()
        {
            name = "Unknown"; price = 0; cost = new Currency(); quantity = 0; producer = "Unknown"; weight = 0;
        }

        public Product(string name, double price, Currency cost, int quantity, string producer, double weight)
        {
            this.name = name; this.price = price; this.cost = cost;
            this.quantity = quantity; this.producer = producer; this.weight = weight;
        }

        public Product(string name, double price, Currency cost)
        {
            this.name = name; this.price = price; this.cost = cost;
            quantity = 1; producer = "Unknown"; weight = 0;
        }

        public Product(Product other)
        {
            name = other.name; price = other.price; cost = new Currency(other.cost);
            quantity = other.quantity; producer = other.producer; weight = other.weight;
        }

        public double GetPriceInUAH()
        {
            return price * cost.ExRate;
        }

        public double GetTotalPriceInUAH()
        {
            return price * cost.ExRate * quantity;
        }

        public double GetTotalWeight()
        {
            return weight * quantity;
        }
    }
}