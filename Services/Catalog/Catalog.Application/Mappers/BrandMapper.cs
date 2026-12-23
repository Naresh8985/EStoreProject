using Catalog.Core.Dtos;
using Catalog.Core.Models;

namespace Catalog.Application.Mappers
{
    public static class BrandMapper
    {

        public static List<BrandDTO>
            ToMapper(this List<BrandModel> model)
        {
           if(model==null)
                throw new ArgumentNullException(nameof(model));
           List<BrandDTO>brandDTOs=new List<BrandDTO>();

           foreach(var item in model)
            {
               brandDTOs.Add(new BrandDTO(
                   item.Id,
                   item.Name
                   ));
          
            }

           return brandDTOs;
        }
    }
}
