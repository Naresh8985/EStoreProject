using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EStoreModel.Models.Products
{
    public class CreateProductModel
    {
        [Required(ErrorMessage="Product Name Should Be Valid")]
        public string ProductName {get;set;}=string.Empty;


        [Required(ErrorMessage = "Product Description Should not Be Empty")]
        public string ProductDescription {get;set;}=string.Empty;


        [Required(ErrorMessage = "Brand ID Should not be Empty")]
        public Guid BrandId {get;set;}



        [Required(ErrorMessage = "Type ID Should not Be Empty")]
        public Guid TypeId {get;set;}


        [Required(ErrorMessage = "Upload Image Should Not Be Empty")]
        public IFormFile? UploadImage {get;set;}=null;


        [Required(ErrorMessage = "Product Cost Should not be Empty")]
        public int ProductCost {get;set;}
     
    }
}
