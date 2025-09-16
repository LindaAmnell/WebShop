namespace WebShop.ProductData
{
    public class Clothing : Product
    {

        public string Size;


        public override string ProductInformation()
        {
            return $" Clothing: {Name} size: {Size} brand: {Brand} Price: {Price} ";
        }

    }
}
