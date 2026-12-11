using System.Net.Http.Json;
using System.Text.Json;
using GR50322.Domain.Models;
using GR50322.Domain.Entities;
namespace GR50322.UI.Services
{
    public class ApiCategoryService(HttpClient httpClient) : ICategoryService
    {
        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var result = await httpClient.GetAsync(httpClient.BaseAddress);
            if (result.IsSuccessStatusCode)
            {
                var categories = await result.Content.ReadFromJsonAsync<List<Category>>();
                return new ResponseData<List<Category>>
                {
                    Data = categories ?? new List<Category>(),
                    Success = categories != null,
                    ErrorMessage = categories != null ? null : "Ошибка чтения API"
                };
            }

            return new ResponseData<List<Category>>
            {
                Success = false,
                ErrorMessage = "Ошибка чтения API"
            };
        }
    }
}
