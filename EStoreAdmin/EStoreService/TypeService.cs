using EStoreModel.Models.Types;
using EStoreModel.ServiceContracts;
using EStoreRepository;

namespace EStoreService
{
    public class TypeService : ITypeService
    {
        private readonly TypeRepository _typeRepository;

        public TypeService(TypeRepository typeRepository)
        {
            _typeRepository=typeRepository;
        }

        public void CreateType(CreateTypeModel createTypeModel)
        {
            if(createTypeModel ==null)
                throw new Exception("Creae TypeModel is null");

            TypeModel typeModel = new TypeModel()
            {
                Id= Guid.NewGuid(),
                Name=createTypeModel.Name
            };

            this._typeRepository.Types.Add(typeModel);
            this._typeRepository.SaveChanges();
        }

        public void DeleteType(Guid Id)
        {
            if(Id==Guid.Empty)
            throw new Exception("Type Id is not null or empty");

            TypeModel?typeModel=
                this._typeRepository.Types.FirstOrDefault(t=> t.Id ==Id);

                this._typeRepository.Types.Remove(typeModel);
                this._typeRepository.SaveChanges();
        }

        public UpdateTypeModel GetTypeById(Guid Id)
        {
            if(Id==Guid.Empty)
                throw new Exception("Type Id is not null or empty");

            TypeModel? typeModel=
                this._typeRepository.Types.FirstOrDefault(t=>t.Id==Id);

            if(typeModel==null)
                throw new Exception("Type not found");

            UpdateTypeModel updateTypeModel = new UpdateTypeModel()
            {
                Id=typeModel.Id,
                Name=typeModel.Name
            };

            return updateTypeModel;
        }

        public List<TypeModel> ListTypes()
        {
           List<TypeModel> types =
                _typeRepository.Types.ToList(); 
            return types;
        }

        public void UpdateType(UpdateTypeModel updateTypeModel)
        {
           if (updateTypeModel==null)
                throw new Exception("Update TypeModel is null");

           TypeModel typeModel= new TypeModel()
           {
               Id=updateTypeModel.Id,
               Name=updateTypeModel.Name
           };

            this._typeRepository.Types.Update(typeModel);
            this._typeRepository.SaveChanges();
       
        }
    }
}
