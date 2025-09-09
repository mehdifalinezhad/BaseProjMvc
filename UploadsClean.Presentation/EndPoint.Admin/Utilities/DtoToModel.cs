using EndPoint.Admin.Models;
using UploadClean.Application.Service.CAtegory.Queries;
using UploadClean.Application.Service.Product.Command;
using UploadClean.Application.Service.Product.Queris;
using static UploadClean.Application.Service.Product.Queris.GetPROductById;

namespace EndPoint.Admin.Utilities
{
    public static class DtoToModel
    {
        public static List<CategoryModel> ListCategoryModelToDto(List<CategoryDtoForList> listDto)
        {
            var models = new List<CategoryModel>();
            foreach (var item in listDto)
            {
                models.Add(new CategoryModel()
                {
                    Id = item.Id,
                    Title = item.Title,
                    ImageUrl = item.FilePath,
                    ImageUrlLow = item.FilePathLow 
                });
            }
            return models;


        }
    
        public static List<ProductModel> productsToMode(List<AddProductDto> dtos)
        {
            var models = new List<ProductModel>();       
            if (dtos!=null)
            { 
         
            foreach(var Item in dtos)
            {
                models.Add(new ProductModel()
                {
                    Id=Item.Id, 
                   ImageUrl=Item.ImageUrl,
                    CategoryName=Item.CategoryName,
                    Ocation=Item.Ocation,
                    Title =Item.name
                });
            }
            }
            return models;
     
        }


        public static GetPROductByIdmodel GetPROductByIdDtoToModel(GetPROductByIdDto dto)
        {

            GetPROductByIdmodel model = new()
            {
                Id=(dto.Id==null)?0:dto.Id,
                Name=(dto.Name==null)?"":dto.Name,
                percentage=(dto.percentage==null)?"":dto.percentage,
                Count = (dto.Count == null)?0:dto.Count,
                CategotyName = (dto.CategoryName == null)?"":dto.CategoryName,
                imageUrl=(dto.imageUrl==null)?"":dto.imageUrl,
                Prise= (dto.Prise == null) ? "" : dto.Prise,

            };
                return model;
        }

    }
}
