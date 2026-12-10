using GR50322.Domain.Entities;
using GR50322.Domain.Models;

namespace GR50322.UI.Services
{
    public class MemoryCategoryService: ICategoryService
    {
        public Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            List<Category> categories = [

            new Category {Id=1, Name="Доминос", NormalizedName="dominos"},
            new Category {Id=2, Name="Лисицца ", NormalizedName="lisizza"},
            new Category {Id=3, Name="Додо", NormalizedName="dodo"},
            new Category {Id=4, Name="Темпо", NormalizedName="tempo"},
            new Category {Id=5, Name="Мания", NormalizedName="mania"},
            new Category {Id=6, Name="Терра", NormalizedName="terra"}
            ];
            var result = new ResponseData<List<Category>>()
            {
                Data = categories, Success = true
            };
            
            return Task.FromResult(result);
        }

    }
}
