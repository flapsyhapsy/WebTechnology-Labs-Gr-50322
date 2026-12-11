using System.Net.Http.Headers;
using System.Net.Http;
using GR50322.Domain.Models;
using GR50322.Domain.Entities;
using System.Text.Json;
using System.Text;

namespace GR50322.UI.Services
{
    public class ApiProductService(HttpClient httpClient) : IProductService
    {
        public Task<ResponseData<Pizza>> CreateProductAsync(Pizza product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseData<Pizza>> GetProductByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseData<ProductListModel<Pizza>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            var uri = httpClient.BaseAddress;
            var queryData = new Dictionary<string, string>();
            queryData.Add("pageNo", pageNo.ToString());
            if (!String.IsNullOrEmpty(categoryNormalizedName))
            {
                queryData.Add("category", categoryNormalizedName);
            }
            var query = QueryString.Create(queryData);
            
            var result = await httpClient.GetAsync(uri + query.Value);
            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadFromJsonAsync<ResponseData<ProductListModel<Pizza>>>();
            };

            var response = new ResponseData<ProductListModel<Pizza>>{ 
                Success = false, ErrorMessage = "Ошибка чтения API" };
            return response;
        }

        public Task UpdateProductAsync(int id, Pizza product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }
    }
}
