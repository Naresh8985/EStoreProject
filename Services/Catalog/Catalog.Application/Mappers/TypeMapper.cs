using Catalog.Core.Dtos;
using Catalog.Core.Models;

namespace Catalog.Application.Mappers
{
    public static class TypeMapper
    {
        public static List<TypeDTO>
            ToTypeList(this List<TypeModel> typeModels)
        {
            if (typeModels == null)
                throw new ArgumentNullException(nameof(typeModels));
            List<TypeDTO> typeDTOs = new List<TypeDTO>();

            foreach (var item in typeModels)
            {
                typeDTOs.Add(new TypeDTO(
                    item.ID,
                    item.Name
                    ));

            }

            return typeDTOs;

        }
    }
}
