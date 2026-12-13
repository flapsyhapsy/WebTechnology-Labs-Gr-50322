using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using GR50322.Domain.Entities;
using GR50322.Domain.Models;
using GR50322.Api.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GR50322.Tests
{
    public class PizzaApiControllerTests : IDisposable
    {
        private readonly DbConnection _connection;
        private readonly DbContextOptions<AppDbContex> _contextOptions;

        public PizzaApiControllerTests()
        {
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            _contextOptions = new DbContextOptionsBuilder<AppDbContex>()
                .UseSqlite(_connection)
                .Options;

            using var context = new AppDbContex(_contextOptions);
            context.Database.EnsureCreated();

            var categories = new Category[]
            {
                new Category { Name = "Доминос", NormalizedName = "dominos" },
                new Category { Name = "Темпо", NormalizedName = "tempo" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            var pizzas = new List<Pizza>
            {
                new Pizza { Name = "Пицца 1", Description = "", Price = 0, Category = categories.First(c => c.NormalizedName == "dominos") },
                new Pizza { Name = "Пицца 2", Description = "", Price = 0, Category = categories.First(c => c.NormalizedName == "dominos") },
                new Pizza { Name = "Пицца 3", Description = "", Price = 0, Category = categories.First(c => c.NormalizedName == "tempo") },
                new Pizza { Name = "Пицца 4", Description = "", Price = 0, Category = categories.First(c => c.NormalizedName == "tempo") },
                new Pizza { Name = "Пицца 5", Description = "", Price = 0, Category = categories.First(c => c.NormalizedName == "tempo") }
            };
            context.Pizzas.AddRange(pizzas);
            context.SaveChanges();
        }

        public void Dispose() => _connection?.Dispose();

        private AppDbContex CreateContext() => new AppDbContex(_contextOptions);

        // Проверка фильтра по категории
        [Fact]
        public async Task ControllerFiltersCategory()
        {
            using var context = CreateContext();
            var category = context.Categories.First();

            var result = await PizzaEndpoints.GetAllPizzasAsync(context, category.NormalizedName);
            var pizzasList = result.Value?.Data?.Items;

            Assert.NotNull(pizzasList);
            Assert.NotEmpty(pizzasList);
            Assert.All(pizzasList, pizza => Assert.Equal(category.Id, pizza.CategoryId));
        }

        // Проверка подсчета количества страниц
        // Первый параметр - размер страницы
        // Второй параметр - ожидаемое количество страниц (при условии, что всего объектов 5)
        [Theory]
        [InlineData(2, 3)]
        [InlineData(3, 2)]
        public async Task ControllerReturnsCorrectPagesCount(int size, int qty)
        {
            using var context = CreateContext();

            var result = await PizzaEndpoints.GetAllPizzasAsync(context, null, 1, size);
            var totalPages = result.Value?.Data?.TotalPages;

            Assert.Equal(qty, totalPages);
        }

        [Fact]
        public async Task ControllerReturnsCorrectPage()
        {
            using var context = CreateContext();

            // При размере страницы 3 и общем количестве объектов 5
            // на 2-й странице должно быть 2 объекта
            Pizza firstItem = context.Pizzas.OrderBy(pizza => pizza.Id).ToArray()[3];

            var result = await PizzaEndpoints.GetAllPizzasAsync(context, null, 2, 3);
            var pizzasList = result.Value?.Data?.Items;
            var currentPage = result.Value?.Data?.CurrentPage;

            Assert.NotNull(pizzasList);
            Assert.Equal(2, currentPage);
            Assert.Equal(2, pizzasList.Count);
            Assert.Equal(firstItem.Id, pizzasList[0].Id);
        }
    }
}