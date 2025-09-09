using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UploadClean.Application.ADOInterface;
using UploadsClean.Common;

namespace UploadClean.Application.Service.Discounts.Queries
{
    public interface IGetDiscountsService
    {
        public ResultDto<List<DiscountDtoLists>> Execute();
    }
    public class GetDiscount: IGetDiscountsService
    {
        private readonly IDataBaseContext _context;

        public GetDiscount(IDataBaseContext context)
        {
            _context = context;
        }

        public ResultDto<List<DiscountDtoLists>> Execute()
        {

            List<DiscountDtoLists> answer = new List<DiscountDtoLists>();
            answer = _context.Sp_GetDiscounts();


            if (answer == null)
            {
                return new ResultDto<List<DiscountDtoLists>>()
                {
                    IsSuccess = false,
                    Message = AppMessage.ERROR
                };
            }
            else if (answer.Count == 0)
            {
                return new ResultDto<List<DiscountDtoLists>>()
                {
                    IsSuccess = false,
                    Message = AppMessage.NOT_FOUND
                };
            }
            else 
            {
                return new ResultDto<List<DiscountDtoLists>>()
                {
                    Data = answer,
                    IsSuccess = true,
                    Message = AppMessage.SUCCESS
                };
            }
        }
    }
    public class DiscountDtoLists
    {
     public int Id { get; set; }    
     public string Title { get; set; }    

     public DateTime FromDate { get; set; }    
     public DateTime ToDate { get; set; }   
    }
}
