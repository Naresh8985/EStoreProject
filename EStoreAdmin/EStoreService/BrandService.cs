using EStoreModel.Models.BrandModels;
using EStoreModel.ServiceContracts;
using EStoreRepository;

namespace EStoreService
{
    public class BrandService:IBrandService
    {
        private readonly BrandRepository _brandRepository;

        public BrandService(BrandRepository brandRepository)
        {
            _brandRepository = brandRepository;

        }

        public void CreateBrand(CreateBrandModel createBrandModel)
        {
           if(createBrandModel==null)
                throw new Exception("BrandName is not null or Empty");

           BrandModel brandModel=new BrandModel() 
           {
               Id=Guid.NewGuid(),
               Name=createBrandModel.Name,
            
           };
            this._brandRepository.Brands.Add(brandModel);
            this._brandRepository.SaveChanges();
        }

        public void DeleteBrand(Guid Id)
        {
            if(Id== Guid.Empty)
                throw new Exception("Brand Id is not null or empty");

            BrandModel? brandModel
            =this._brandRepository.Brands.Where(e=>e.Id==Id).FirstOrDefault();

            if(brandModel == null)
                throw new Exception("Brand Model is not null or empty");

            this._brandRepository.Remove(brandModel);
            this._brandRepository.SaveChanges();
        }

        public UpdateBrandModel GetBrandById(Guid Id)
        {
            if(Id==Guid.Empty)
                throw new Exception("Brand Id is not null or Empty");

            BrandModel?brandModel
                =this._brandRepository.Brands
                .Where(e=>e.Id==Id).FirstOrDefault();

            UpdateBrandModel updateBrandModel = new UpdateBrandModel()
            {
                Id=brandModel.Id,
                Name=brandModel.Name,
            }; 

             return updateBrandModel;
        }

        public List<BrandModel> ListBrands() 
        {
            List<BrandModel> brandModels=
                this._brandRepository.Brands.ToList();

            //    new List<BrandModel>();

            //brandModels.Add(new BrandModel 
            //{
            //    Id=Guid.NewGuid(),Name="Brand1"
            //});

            //   brandModels.Add(new BrandModel 
            //{
            //    Id=Guid.NewGuid(),Name="Brand2"
            //});

            //   brandModels.Add(new BrandModel 
            //{
            //    Id=Guid.NewGuid(),Name="Brand3"
            //});
            return brandModels;
        }

        public void UpdateBrand(UpdateBrandModel updateBrandModel)
        {
            if(updateBrandModel==null)
            throw new NotImplementedException();

            BrandModel brandModel =new BrandModel()
            {
                Id=updateBrandModel.Id,
                Name=updateBrandModel.Name,
            };
            this._brandRepository.Brands.Update(brandModel);
            this._brandRepository.SaveChanges();
        }
    }
}
