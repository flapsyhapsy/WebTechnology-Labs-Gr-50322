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
        public async Task<ResponseData<Pizza>> CreateProductAsync(Pizza product, IFormFile? formFile)
        {
            var responseData = new ResponseData<Pizza>();

            var response = await httpClient.PostAsJsonAsync(httpClient.BaseAddress, product);
            if (!response.IsSuccessStatusCode)
            {
                responseData.Success = false;
                responseData.ErrorMessage = $"Не удалось создать объект: {response.StatusCode}";
                return responseData;
            }

            var createdPizza = await response.Content.ReadFromJsonAsync<Pizza>();
            responseData.Data = createdPizza;

            if (formFile != null && createdPizza is not null && createdPizza.Id > 0)
            {
                var baseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/');
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{baseUrl}/{createdPizza.Id}")
                };

                var content = new MultipartFormDataContent();
                var streamContent = new StreamContent(formFile.OpenReadStream());
                content.Add(streamContent, "image", formFile.FileName);
                request.Content = content;

                var uploadResponse = await httpClient.SendAsync(request);
                if (!uploadResponse.IsSuccessStatusCode)
                {
                    responseData.Success = false;
                    responseData.ErrorMessage = $"Не удалось сохранить изображение: {uploadResponse.StatusCode}";
                    return responseData;
                }
            }

            return responseData;
        }


        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseData<Pizza>> GetProductByIdAsync(int id)
        {
            var baseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/');
            var response = await httpClient.GetAsync($"{baseUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<Pizza>>()
                    ?? new ResponseData<Pizza>
                    {
                        Success = false,
                        ErrorMessage = "Пустой ответ от API"
                    };
            }

            return new ResponseData<Pizza>
            {
                Success = false,
                ErrorMessage = $"Ошибка чтения API: {response.StatusCode}"
            };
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
