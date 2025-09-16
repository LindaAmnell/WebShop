namespace WebShop.ProductData
{
    public class Book : Product
    {

        public string Author;


        public override string ProductInformation()
        {
            return $" The book {Name} was writen by {Author} and published by {Brand}. Pris is {Price}";
        }

    }
}
