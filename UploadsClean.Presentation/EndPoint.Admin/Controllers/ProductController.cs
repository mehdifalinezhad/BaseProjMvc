using EndPoint.Admin.Models;
using EndPoint.Admin.Utilities;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using System.Collections.Generic;
using UploadClean.Application.Service.CAtegory.Queries;
using UploadClean.Application.Service.Discounts.Queries;
using UploadClean.Application.Service.Product.Command;
using UploadClean.Application.Service.Product.Queris;
using UploadsClean.Common;

namespace EndPoint.Admin.Controllers
{
    public class ProductController : Controller
    {

        private readonly IAddProductService _addProduct;
        private readonly IToastNotification _notiShow;
        private readonly IGetAllCateqoryService _getAllCateqory;
        private readonly IGetProductsService _getProducts;
        private readonly IGetDiscountsService _getDiscount;
        private readonly IGetPROductByIdService _getPROductByIdService;


        public ProductController(IAddProductService addProduct, IToastNotification notiShow, IGetAllCateqoryService getAllCateqory, IGetProductsService tgrtProductsS, IGetDiscountsService getDiscount, IGetPROductByIdService getPROductByIdService)
        {
            _addProduct = addProduct;
            _notiShow = notiShow;
            _getAllCateqory = getAllCateqory;
            _getProducts = tgrtProductsS;
            _getDiscount = getDiscount;
            _getPROductByIdService = getPROductByIdService;
        }

        public IActionResult AddProduct()
        {
            ResultDto<List<CategoryDtoForList>> resultCat = _getAllCateqory.Execute();
            ViewBag.CAtegory = DropDownList.Execute(UploadsClean.Common.Request.category, resultCat.Data);
            ResultDto<List<DiscountDtoLists>> dicCountRsult = _getDiscount.Execute();
            ViewBag.Discount = DropDownList.Execute(UploadsClean.Common.Request.DisCount, dicCountRsult.Data);
            return View();
        }



        [HttpPost]
        public IActionResult AddProduct(ProductModel model)
        {
            AddProductDto dtoToAdd = ModelToDto.AddproductToModel(model);
            ResultDto<List<DiscountDtoLists>> dicCountRsult = _getDiscount.Execute();
            ViewBag.Discount = DropDownList.Execute(UploadsClean.Common.Request.DisCount, dicCountRsult.Data);
           
            ResultDto resultDto = _addProduct.Execute(dtoToAdd);
            if (!resultDto.IsSuccess)
            {
                _notiShow.AddAlertToastMessage("ناتوان در درج محصول");
                ResultDto<List<CategoryDtoForList>> resultCat = _getAllCateqory.Execute();

                ViewBag.CAtegory = DropDownList.Execute(UploadsClean.Common.Request.category, resultCat.Data);

                return View();

            }
            ResultDto<List<CategoryDtoForList>> resultCat2 = _getAllCateqory.Execute();

            ViewBag.CAtegory = DropDownList.Execute(UploadsClean.Common.Request.category, resultCat2.Data);

            _notiShow.AddSuccessToastMessage(AppMessage.SUCCESS);
            return RedirectToAction(nameof(ListProduct));
        }
      
        public IActionResult ListProduct()
        {
            ResultDto<List<AddProductDto>> resultDto = _getProducts.Execute();

            if (!resultDto.IsSuccess)
            {
                _notiShow.AddErrorToastMessage("ناتوان در لود محصولات");
                List<ProductModel> models = new List<ProductModel>();
                return View(models);
            }
            List<ProductModel> productDtos = DtoToModel.productsToMode(resultDto.Data);

            return View(productDtos);
        }

        public IActionResult GetproductById(int Id)
        {
           ResultDto<GetPROductByIdDto> oneproduct = _getPROductByIdService.Execute(Id);

       
            GetPROductByIdmodel model = DtoToModel.GetPROductByIdDtoToModel(oneproduct.Data);
            ResultDto<List<CategoryDtoForList>> resultCat = _getAllCateqory.Execute();

            ViewBag.CAtegory = DropDownList.Execute(UploadsClean.Common.Request.category, resultCat.Data);
            ResultDto<List<DiscountDtoLists>> dicCountRsult = _getDiscount.Execute();
            ViewBag.Discount = DropDownList.Execute(UploadsClean.Common.Request.DisCount, dicCountRsult.Data);
            return View(model);
        }
         

    }
}