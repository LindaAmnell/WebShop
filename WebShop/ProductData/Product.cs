namespace WebShop.ProductData
{
    public class Product
    {
        public static double GlobolDiscount = 0.0;
        public static int NextId = 1;
        public static int TotalCount = 0;

        public int Id;
        public string Name;
        public string Brand;
        public double Price;


        public Product()
        {
            Id = NextId;
            NextId++;
            TotalCount++;
        }

        public virtual string ProductInformation()
        {
            return $" name: {Name} brand: {Brand} Price: {Price} ";
        }

        public string ProductDetails()
        {
            return $"{Id} | {Name} | {Price}";
        }

        public virtual double FinalPrice()
        {
            double discount = 1 - GlobolDiscount;
            return Price * discount;
        }


        public static void SetGlobalDiscount(double percent)
        {
            GlobolDiscount = percent / 100;
        }



    }
}
