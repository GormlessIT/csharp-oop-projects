public class ServiceProduct : Product, IServiceProduct
{
    //Instance Variables
    public SubscriptionType subscriptionType {get; set;}

    //Constructor
    public ServiceProduct(string? productName, string? productDesc, double price, SubscriptionType subscriptionType) : base (productName, productDesc, price)
    {
        this.subscriptionType = subscriptionType;
    }

    public void SendSubscriptionDetails(Customer customer)
    {
        Console.WriteLine($"The service {productName} ({subscriptionType}) for {customer.name} has been added to your subscription");
    }

    public void NotifyCustomer(Customer customer)
    {
        Console.WriteLine($"The product: {productDesc} (£{price}) for {customer.name} will be added to your subscriptions");
    }
}