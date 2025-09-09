using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UploadClean.Application.ADOInterface;
using UploadClean.Application.Service.Product.Command;
using UploadsClean.Common;

namespace UploadClean.Application.Service.Product.Queris
{
    public interface IGetProductsService
    {
        public ResultDto<List<AddProductDto>> Execute();

    }
    public class GetProducts : IGetProductsService
    {
        private readonly IDataBaseContext _context;

        public GetProducts(IDataBaseContext context)
        {
            _context = context;
        }

        public ResultDto<List<AddProductDto>> Execute()
        {
            List<AddProductDto> productDtos = _context.Sp_GetProducts();
            if (productDtos == null)
            {
                return new ResultDto<List<AddProductDto>>()
                {
                    IsSuccess = false,
                    Message = AppMessage.SUCCESS
                };

            }
            else if (productDtos.Count == 0)
            {

                return new ResultDto<List<AddProductDto>>()
                {
                    IsSuccess = true,
                    Message = AppMessage.NOT_FOUND
                };

            }
            else
            {
                return new ResultDto<List<AddProductDto>>()
                {
                    IsSuccess = true,
                    Message = AppMessage.NOT_FOUND,
                    Data = productDtos


                };

            }

        }

    }

}

	



