namespace Basket.Core.Models
{
    public record CartInformation(
        Guid ProductID,
        string ProductName,
        string ProductDescription,
        string ProductImage,
        decimal ProductPrice,
        decimal ProductQuantity);
}