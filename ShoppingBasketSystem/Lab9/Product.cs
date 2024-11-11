public class Product
{
    //Instance variables
    protected string? productName {get; set;}
    protected string? productDesc {get; set;}
    protected double price {get; set;}
    protected bool shipped {get; set;}

    //Constructor
    public Product(string? productName, string? productDesc, double price)
    {
        this.productName = productName;
        this.productDesc = productDesc;
        this.price = price;
    }

    public override string ToString()
    {
        string? st = $"Product Name: {productName}\tPrice: {price}\nDescription: {productDesc}";
        st += $"Has the product been shipped? {shipped}";
        return st;
    }
}