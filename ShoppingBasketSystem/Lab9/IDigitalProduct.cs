public interface IDigitalProduct: IProduct
{
    public int maxDownloads {get; set;}
    
    public void SendDownloadLink(Customer customer);
}