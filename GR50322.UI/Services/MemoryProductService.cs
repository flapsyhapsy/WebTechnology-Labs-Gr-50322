using Microsoft.AspNetCore.Mvc;
using GR50322.Domain.Entities;
using GR50322.Domain.Models;

namespace GR50322.UI.Services
{
    public class MemoryProductService : IProductService
    {
        private readonly ICategoryService _categoryService;
        private readonly IConfiguration _config;
        
        List<Pizza> _pizzas;
        List<Category> _categories;
        public MemoryProductService([FromServices] IConfiguration config, ICategoryService categoryService)
        {
            _categories = categoryService.GetCategoryListAsync().Result.Data;
            _config = config;
            SetupData();
        }

        /// <summary>
        /// Инициализация списков
        /// </summary>
        private void SetupData()
        {
            _pizzas = new List<Pizza>
            {
            new Pizza {Id = 1, Name="Аляска",
                Description="Соус Бургер, Сыр моцарелла, Мюнхенские колбаски, Лук",
                Price =33.99, Image="Images/Аляска.png",
                CategoryId= _categories.Find(c=>c.NormalizedName.Equals("dominos")).Id},

            new Pizza {Id = 2, Name="Том Ям",
                Description="соус Том Ям, моцарелла, креветки, лук, шампиньоны, томаты",
                Price =37.99, Image="Images/Том_ям.png",
                CategoryId= _categories.Find(c=>c.NormalizedName.Equals("dominos")).Id},

            new Pizza {Id = 3, Name="Мега Смаженка",
                Description="Фирменный томатный соус, ветчина, моцарелла, сладкий перец , маринованные огурчики , чеддер и пармезан",
                Price =37.99, Image="Images/Мега_Смаженка.png",
                CategoryId= _categories.Find(c=>c.NormalizedName.Equals("dodo")).Id},

            new Pizza {Id = 4, Name="ПиццаМания - 1 метр",
                Description="Сырный соус, Моцарелла, грудинка в/к, лук карамельный, классические итальянские колбаски Pepperoni",
                Price =65.10, Image="Images/ПиццаМания_-1_метр.png",
                CategoryId= _categories.Find(c=>c.NormalizedName.Equals("mania")).Id},

            new Pizza {Id = 5, Name="Шпроты-пицца",
                Description="шпроты в масле, соленые огурцы, сыр твердый, сыр моцарелла, майонез / лимон",
                Price =33.90, Image="Images/Шпроты_пицца.png",
                CategoryId= _categories.Find(c=>c.NormalizedName.Equals("lisizza")).Id},
            };
        }
        public Task<ResponseData<ProductListModel<Pizza>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            // объект результата
            ResponseData<ProductListModel<Pizza>> result = new();
            // Id категории для фильтрации
            int? categoryId = null;

            // если требуется фильтрация, то найти Id категории
            // с заданным categoryNormalizedName
            if (categoryNormalizedName != null)
            {
                categoryId = _categories
                    .Find(c => c.NormalizedName.Equals(categoryNormalizedName))
                    ?.Id;

                // Выбрать объекты, отфильтрованные по Id категории,
                // если этот Id имеется
            }
                var data = _pizzas
                    .Where(d => categoryId == null || d.CategoryId.Equals(categoryId))?
                    .ToList();

                // получить размер страницы из конфигурации
                //int pageSize = _config.GetSection("ItmesPerPage").Get<int>();
                //// получить общее количество страниц
                //int totalPages = (int)Math.Ceiling(data.Count / (double)pageSize);

                //// Создать модель для отображения списка
                //var listData = new ProductListModel<Pizza>()
                //{
                //    Items = data.Skip((pageNo - 1) * pageSize).Take(pageSize).ToList(),
                //    CurrentPage = pageNo,
                //    TotalPages = totalPages
                //};

                //result.Data = listData;

                //// Если список пустой
                //if(data.Count==0)
                //{
                //    result.Success = false;
                //    result.ErrorMessage = "Нет объектов в выбранной категории";
                //}

                // Вернуть результат
                result.Data = new ProductListModel<Pizza> { Items = data };
                return Task.FromResult(result);
            
        }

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

        public Task UpdateProductAsync(int id, Pizza product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }
    }
}
