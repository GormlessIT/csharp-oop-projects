public class Customer
{
    //Instance Variables
    public string? name {get; private set;}
    public string? address {get; private set;}

    //Constructor
    public Customer(string? name, string? address)
    {
        this.name = name;
        this.address = address;
    }

    public override string ToString()
    {
        string? st = $"Customer Name: {name}\nAddress: {address}";
        return st;
    }
}