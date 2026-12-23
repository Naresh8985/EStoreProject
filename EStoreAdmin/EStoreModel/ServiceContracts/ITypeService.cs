using EStoreModel.Models.Types;

namespace EStoreModel.ServiceContracts
{
    public interface ITypeService
    {
        List<TypeModel>ListTypes();

        void CreateType(CreateTypeModel createTypeModel);

        void DeleteType(Guid Id);

        UpdateTypeModel GetTypeById(Guid Id);

        void UpdateType(UpdateTypeModel updateTypeModel);
    }
}
