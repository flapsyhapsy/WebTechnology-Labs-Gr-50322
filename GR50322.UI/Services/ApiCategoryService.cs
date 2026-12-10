using System.Net.Http.Json;
using System.Text.Json;
using GR50322.Domain.Models;
using GR50322.Domain.Entities;
namespace GR50322.UI.Services
{
    public class ApiCategoryService(HttpClient httpClient) : ICategoryService
    {
        public Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            throw new NotImplementedException();
        }
    }
}
