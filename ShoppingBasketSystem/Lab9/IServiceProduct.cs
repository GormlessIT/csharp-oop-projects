public interface IServiceProduct: IProduct
{
    public SubscriptionType subscriptionType {get; set;}

    public void SendSubscriptionDetails(Customer customer);
}