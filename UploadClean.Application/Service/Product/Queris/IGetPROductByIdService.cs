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
    public interface IGetPROductByIdService
    {
        public ResultDto<GetPROductByIdDto> Execute(int Id);
    }
    public class GetPROductById : IGetPROductByIdService
    {
        private readonly IDataBaseContext _context;

        public GetPROductById(IDataBaseContext context)
        {
            _context = context;
        }


        public ResultDto<GetPROductByIdDto> Execute(int Id)
        {

            GetPROductByIdDto productDtos = _context.Sp_GetPROductById(Id);
            if (productDtos == null)
            {
                return new ResultDto<GetPROductByIdDto>()
                {
                    IsSuccess = false,
                    Message = AppMessage.ERROR
                    
                };

            }

            else
            {
                return new ResultDto<GetPROductByIdDto>()
                {
                    IsSuccess = true,
                    Message = AppMessage.SUCCESS,
                    Data = productDtos
                };


            }

        }
    }
    public class GetPROductByIdDto
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Prise { get; set; }
        public int DisCoutFkey { get; set; }
        public string imageUrl { get; set; }
        public string discount { get; set; }
        public int Count { get; set; }
        public string percentage { get; set; }
        public string OcationName { get; set; }
        public string CategoryName { get; set; }

    }



}
