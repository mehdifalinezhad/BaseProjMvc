using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UploadClean.Application.ADOInterface;
using UploadClean.Application.Service;
using UploadClean.Application.Service.CAtegory.Command;
using UploadClean.Application.Service.CAtegory.Queries;
using UploadClean.Application.Service.Discounts.Queries;
using UploadClean.Application.Service.Product.Command;
using UploadClean.Application.Service.Product.Queris;
using UploadsClean.Common.Core.Application.Services.Users.Queries.GetRoles;

namespace UploadsClean.Persistence.DataBaceContext
{
    public class DataBaseContext : IDataBaseContext
    {
        private readonly IConfiguration _configuration;
        private string defaultConnection;
        public DataBaseContext(IConfiguration configuration)
        {
            _configuration = configuration;
            defaultConnection = _configuration.GetSection("connectionStrings").GetSection("defaultConnection").Value;
        }

        public List<GetAllProductDto> GetAllProduct()
        {
            List<GetAllProductDto> Dto = new List<GetAllProductDto>();

            return Dto;
        }
        public UserInfoList_Dto MNG_UserGetByMobileNumber(string UserName)
        {
            return new UserInfoList_Dto();
        }
        public int Sp_AddCategory(AddCategoryDto dto)
        {

            SqlConnection connection = new SqlConnection(defaultConnection);
            SqlCommand command = new SqlCommand("SP_AddCategoyStore", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Title", dto.Title);
            command.Parameters.AddWithValue("@FilePath", dto.FilePath);
            command.Parameters.AddWithValue("@FilePathLow", dto.FilePathLow);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                return 1;
            }
            catch
            {
                return -1;
            }
            finally
            {
                connection.Close();
            }
        }


        public List<CategoryDtoForList> SpGetCategoryList()
        {
            SqlConnection connection = new SqlConnection(defaultConnection);
            SqlCommand command = new SqlCommand("SpGetCategoryListStore", connection);
            //OutPut Parametrs
           // command.Parameters.Add(new SqlParameter("@qqq",SqlDbType.Int)).Direction= ParameterDirection.Output; 
            command.CommandType = System.Data.CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            try
            {
                connection.Open();

                dt.Load(command.ExecuteReader());
                //int a = Convertor.ToInt(command.Parameters["@qqq"].Value));
              
                List<CategoryDtoForList> dtos = new List<CategoryDtoForList>();


                foreach (DataRow item in dt.Rows)
                {

                    dtos.Add(new CategoryDtoForList()
                    {
                        Id = item["id"].ToInt(),
                        Title = item["Title"].ToString(),
                        FilePath = item["FilePath"].ToString(),
                        FilePathLow = item["FilePathLow"].ToString()
                    });
                }

                return dtos;
            }
            catch
            {
                return new List<CategoryDtoForList>();

            }
            finally
            {
                connection.Close();
            }
        }


        public int Sp_delCAtegory(int Id)
        {
            SqlConnection sqlConnection = new SqlConnection(defaultConnection);
            SqlCommand command = new SqlCommand("SpDelCategory_Del", sqlConnection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Id",Id);
            //command.Parameters.Add(new SqlParameter("@Id", Id));
            try
            {
                sqlConnection.Open();
                command.ExecuteNonQuery();
                return 1;
            }
            catch
            {
                return -1;
            }
            finally
            {
                sqlConnection.Close();
            }

        }

        public int Sp_AddProduct(AddProductDto dto)
        {
            SqlConnection sc = new SqlConnection(defaultConnection);
            SqlCommand command = new SqlCommand("SP_AddProduct", sc);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@Title", dto.name));
            command.Parameters.Add(new SqlParameter("@imageUrl", dto.ImageUrl));
            command.Parameters.Add(new SqlParameter("@Count", dto.Count));
            command.Parameters.Add(new SqlParameter("@Prise", dto.prise));
            command.Parameters.Add(new SqlParameter("@CategoryId", dto.CategoryId));
            command.Parameters.Add(new SqlParameter("@Discount", dto.Discount));
            //command.Parameters.Add(new SqlParameter("@Resultval", SqlDbType.Int)).Direction = ParameterDirection.Output;
            try
            {
                sc.Open();
                command.ExecuteNonQuery();
              //command.Parameters["@Resultval"].Value.ToInt();
                return 1;
            }
                catch
                {
                    return -1;
            }
            finally 
            {

                sc.Close();
            }
        }

        public List<AddProductDto> Sp_GetProducts()
        {

            SqlConnection sc = new SqlConnection(defaultConnection);
            SqlCommand command = new SqlCommand("Sp_GetProducts", sc);
            command.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            try
            {
                sc.Open();
                dt.Load(command.ExecuteReader());
                List<AddProductDto> addProductsDto = new();
                foreach (DataRow item in dt.Rows)
                {
                    addProductsDto.Add(new AddProductDto()
                    {

                        Id = item["Id"].ToInt(),
                        CategoryName = item["title"].ToString(),
                        ImageUrl = item["imageUrl"].ToString(),
                        name = item["Name"].ToString(),
                        prise = item["Price"].ToString(),
                        Count = item["Count"].ToInt(),
                        Ocation = item["OcationTitle"].ToString()

                    });

                }
                return addProductsDto;

            }
            catch
            {
                return null;
            }
            finally
            {

                sc.Close();

            }

        }
        public List<DiscountDtoLists> Sp_GetDiscounts()
        {
            SqlConnection sc = new SqlConnection(defaultConnection);
            SqlCommand command = new SqlCommand("Sp_GetDiscount", sc);
            command.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            try
            {
                sc.Open();
                dt.Load(command.ExecuteReader());
                List< DiscountDtoLists > discounts = new();
                foreach (DataRow item in dt.Rows)
                {
                    discounts.Add(new DiscountDtoLists()
                    {
                        Id = item["Id"].ToInt(),
                        Title = item["percentage"].ToString(),
                        FromDate = Convertor.ToDateTime(item["FromDate"]),
                        ToDate = Convertor.ToDateTime(item["ToDate"])
                    });
                }
                return discounts;
            }
            catch
            {
                return null;
            }
            finally
            {
                sc.Close();
            }
        }

        public GetPROductByIdDto Sp_GetPROductById(int Id)
        {

            SqlConnection sc = new SqlConnection(defaultConnection);
            SqlCommand command = new SqlCommand("Sp_GetPROductById", sc);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@Id", Id));
            DataTable dt = new DataTable();

            try
            {
               sc.Open();
                 dt.Load(command.ExecuteReader());
               GetPROductByIdDto dto = new()
               {
                    Id = dt.Rows[0]["id"].ToInt(),
                    Name = dt.Rows[0]["ProductName"].ToString(),
                    Prise = dt.Rows[0]["Price"].ToString(),
                    DisCoutFkey = dt.Rows[0]["Discount"].ToInt(),
                     discount = dt.Rows[0]["discount"].ToString(),
                    Count = dt.Rows[0]["Count"].ToInt(),
                    percentage = dt.Rows[0]["percentage"].ToString(),
                    imageUrl = dt.Rows[0]["ImageUrl"].ToString(),

               };
                
                return dto;
            }
            catch
            {
                return new GetPROductByIdDto();
            }
            finally
            {

                sc.Close();

            }

        }

    }
}    