namespace WebShop.ProductData
{
    public class Electronics : Product
    {

        public int WarrantyYears;


        public override string ProductInformation()
        {
            return $" Type: {Name} brand: {Brand} price: {Price}, years of warrenty {WarrantyYears}.";
        }


    }
}
