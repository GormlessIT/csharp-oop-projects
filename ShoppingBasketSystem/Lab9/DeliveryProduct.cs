public class DeliveryProduct : Product, IDeliveryProduct
{
    //Instance variables
    public string? time {get; set;}

    public DeliveryProduct(string? productName, string? productDesc, double price, string? time) : base (productName, productDesc, price)
    {
        this.time = time;
    }

    public void DeliverMeal(Customer customer)
    {
        Console.WriteLine($"The ordered meal: {productDesc} (£{price}) for {customer.name} is on its way (ATA {time})");
    }

    public void NotifyCustomer(Customer customer)
    {
        Console.WriteLine($"The ordered meal {productName} will be delivered for {customer.name} at your door at {time}");
    }
}