using System.Security.Cryptography.X509Certificates;

public class ShoppingCart
{
    private static List<IProduct>? cart;
    private static Customer? customer;

    public static void CreateTestData()
    {
        cart = CreateRandomCart();
        customer = GetRandomCustomer();

    }

    public static void NotifyCustomers()
    {
        if (cart != null && customer != null)
        {
            foreach (IProduct product in cart)
            {
                product.NotifyCustomer(customer);
            }
        }
    }

    public static void ShipToCustomers()
    {
        if (cart != null && customer != null)
        {
            foreach (IProduct product in cart)
            {
                if (product is IStandardProduct)
                {
                    ((IStandardProduct)product).ScheduleDelivery(customer);
                }

                else if (product is IDigitalProduct)
                {
                    ((IDigitalProduct)product).SendDownloadLink(customer);
                }

                else if (product is IServiceProduct)
                {
                    ((IServiceProduct)product).SendSubscriptionDetails(customer);
                }
            }
        }
    }

    private static List<IProduct> CreateRandomCart()
    {
        Random random = new Random();
        double threshold = 0.4;
        List<IProduct> productList = [];

        if (random.NextDouble() > threshold)
            productList.Add(new StandardProduct("FA 2025", "Football FA 2025", 49.59));
        if (random.NextDouble() > threshold)
            productList.Add(new StandardProduct("FP001", "Fountain pen: How to write", 109.85));
        if (random.NextDouble() > threshold)
            productList.Add(new StandardProduct("MAC01", "MAC Keyboard", 25.99));
        if (random.NextDouble() > threshold)
            productList.Add(new DigitalProduct("CodeC#205", "how to compute in C# code PDF", 36.00, 5));
        if (random.NextDouble() > threshold)
            productList.Add(new ServiceProduct("HowTo099", "Faster shopping subscription", 99.00, SubscriptionType.YEARLY));
        if (random.NextDouble() > threshold)
            productList.Add(new DeliveryProduct("Pizza05", "All Meat pizza (medium size)", 12.50, "8:30PM"));
        return productList;
    }

    private static Customer GetRandomCustomer()
    {
        Random random = new Random();
        double threshold = 0.5;

        Customer customer = new Customer("Steph", "Aberdeen");

        if (random.NextDouble() > threshold)
        {
            customer = new Customer("JCG", "Aberdeen");
            return customer;
        }
        else if (random.NextDouble() > threshold)
        {
            customer = new Customer("Roger", "Glasgow");
            return customer;
        }
        else if (random.NextDouble() > threshold)
        {
            customer = new Customer("Marlen", "Edinburgh");
            return customer;
        }
        return customer;
    }
}