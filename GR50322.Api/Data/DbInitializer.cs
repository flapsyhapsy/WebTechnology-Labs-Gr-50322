using GR50322.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GR50322.Api.Data
{
    public static class DbInitializer
    {
        public static async Task PopulateAsync(AppDbContex context)
        {
            await context.Database.MigrateAsync();


            // Uri проекта
            var uri = "https://localhost:7002/";
            
            // Заполнение данными
            if (!context.Categories.Any() && !context.Pizzas.Any())
            {
                var categories = new Category[]
                {
                    new Category {Name="Доминос", NormalizedName="dominos"},
                    new Category {Name="Лисицца", NormalizedName="lisizza"},
                    new Category {Name="Додо", NormalizedName="dodo"},
                    new Category {Name="Темпо", NormalizedName="tempo"},
                    new Category {Name="Мания", NormalizedName="mania"},
                    new Category {Name="Терра", NormalizedName="terra"}
                };
                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
                var pizzas = new List<Pizza>
                    {
                    new Pizza {Name="Аляска",
                        Description="Соус Бургер, Сыр моцарелла, Мюнхенские колбаски, Лук",
                        Price =33.99,
                        Category = categories.FirstOrDefault(c=>c.NormalizedName.Equals("dominos")),
                        Image=uri+"Images/Аляска.png" },

                    new Pizza {Name="Том Ям",
                        Description="соус Том Ям, моцарелла, креветки, лук, шампиньоны, томаты",
                        Price =37.99,
                        Category = categories.FirstOrDefault(c=>c.NormalizedName.Equals("dominos")),
                        Image=uri+"Images/Том_ям.png" },

                    new Pizza {Name="Мега Смаженка",
                        Description="Фирменный томатный соус, ветчина, моцарелла, сладкий перец , маринованные огурчики , чеддер и пармезан",
                        Price =37.99,
                        Category= categories.FirstOrDefault(c=>c.NormalizedName.Equals("dodo")),
                        Image=uri+"Images/Мега_Смаженка.png" },

                    new Pizza {Name="ПиццаМания - 1 метр",
                        Description="Сырный соус, Моцарелла, грудинка в/к, лук карамельный, классические итальянские колбаски Pepperoni",
                        Price =65.10,
                        Category= categories.FirstOrDefault(c=>c.NormalizedName.Equals("mania")),
                        Image=uri + "Images/ПиццаМания_-1_метр.png" },

                    new Pizza {Name="Шпроты-пицца",
                        Description="шпроты в масле, соленые огурцы, сыр твердый, сыр моцарелла, майонез / лимон",
                        Price =33.90,
                        Category= categories.FirstOrDefault(c=>c.NormalizedName.Equals("lisizza")),
                        Image=uri + "Images/Шпроты_пицца.png" },
                    };
                await context.AddRangeAsync(pizzas);
                await context.SaveChangesAsync();
            }

        }
    }

}
