using System.Reflection.Metadata.Ecma335;

public class StandardProduct : Product, IStandardProduct
{
    //Constructor
    public StandardProduct(string? productName, string? productDesc, double price) : base (productName, productDesc, price)
    {}   

    public void ScheduleDelivery(Customer customer)
    {
        Console.WriteLine($"Your product {productName} is on its way to {customer.address}");
    }

    public void NotifyCustomer(Customer customer)
    {
        Console.WriteLine($"The product {productDesc} (£{price}) has been shipped to {customer.name}");
    }
}