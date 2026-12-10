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

        public Task<ResponseData<ProductListModel<Pizza>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductAsync(int id, Pizza product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }
    }
}
