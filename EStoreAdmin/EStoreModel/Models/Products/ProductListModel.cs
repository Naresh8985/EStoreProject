namespace EStoreModel.Models.Products
{
    public class ProductListModel
    {
         public Guid Id {get; set;}

        public string ProductName {get;set;}=string.Empty;

        public string ProductDescription {get;set;}=string.Empty;

        public string BrandName {get;set;}

        public string TypeName {get;set;}

        public string ImageName {get;set;}=string.Empty;

        public string ImagePath {get;set;}=string.Empty;

        public int ProductCost {get;set;}

        public int GST {get;set;}

        public decimal TotalProductCost {get;set;}
    }
}
