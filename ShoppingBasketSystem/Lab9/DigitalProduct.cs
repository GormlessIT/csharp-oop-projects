public class DigitalProduct : Product, IDigitalProduct
{
    //Instance Variables
    public int maxDownloads {get; set;} = 5;
    public int downloadAttempts {get; set;} = 0;

    //Constructor
    public DigitalProduct(string? productName, string? productDesc, double price, int downloadAttempts) : base (productName, productDesc, price)
    {
        this.downloadAttempts = downloadAttempts;
    }

    public void SendDownloadLink(Customer customer)
    {
        if (downloadAttempts < maxDownloads)
        {
            downloadAttempts++;

            Console.WriteLine($"The product {productName} for {customer.name} is available to download");
            Console.WriteLine($"Downloads left: {maxDownloads - downloadAttempts}");
        }

        else
        {
            Console.WriteLine($"Downloads left = {maxDownloads - downloadAttempts}\nMax download limit has been reached!");
        }
    }

    public void NotifyCustomer(Customer customer)
    {
        Console.WriteLine($"The product: {productDesc} (£{price}) for {customer.name} will be available to download");
    }
}