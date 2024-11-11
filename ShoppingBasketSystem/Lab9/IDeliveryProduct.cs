public interface IDeliveryProduct : IProduct
{
    public string? time {get; set;}
    public void DeliverMeal(Customer customer);
}