using GR50322.Api.Data;
using GR50322.Domain.Entities;
using GR50322.Domain.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

public static class PizzaEndpoints
{
    public static void MapPizzaEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Pizza").WithTags(nameof(Pizza));

        group.MapGet("/", async (
             AppDbContex db,
             string? category = null,
             int pageNo = 1,
             int pageSize = 3) =>
        {
            var query = db.Pizzas
                .Include(d => d.Category)
                .Where(d => string.IsNullOrEmpty(category) ||
                            (d.Category != null && d.Category.NormalizedName == category));

            var totalCount = await query.CountAsync();
            var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)pageSize);

            if (pageNo < 1) pageNo = 1;
            if (pageNo > totalPages) pageNo = totalPages;

            var items = await query
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var listData = new ProductListModel<Pizza>
            {
                Items = items,
                CurrentPage = pageNo,
                TotalPages = totalPages
            };

            var response = new ResponseData<ProductListModel<Pizza>>
            {
                Data = listData,
                Success = items.Count > 0,
                ErrorMessage = items.Count > 0 ? null : "Нет объектов в выбранной категории"
            };

            return TypedResults.Ok(response);
        })
         .WithName("GetAllPizzas");

        group.MapGet("/{id}", async Task<Results<Ok<Pizza>, NotFound>> (int id, AppDbContex db) =>
        {
            return await db.Pizzas.AsNoTracking()
                .FirstOrDefaultAsync(model => model.Id == id)
                is Pizza model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetPizzaById");

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, Pizza pizza, AppDbContex db) =>
        {
            var affected = await db.Pizzas
                .Where(model => model.Id == id)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(m => m.Id, pizza.Id)
                .SetProperty(m => m.Name, pizza.Name)
                .SetProperty(m => m.Description, pizza.Description)
                .SetProperty(m => m.Price, pizza.Price)
                .SetProperty(m => m.Image, pizza.Image)
                .SetProperty(m => m.CategoryId, pizza.CategoryId)
                
        );

            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdatePizza");

        group.MapPost("/", async (Pizza pizza, AppDbContex db) =>
        {
            db.Pizzas.Add(pizza);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Pizza/{pizza.Id}",pizza);
        })
        .WithName("CreatePizza");

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, AppDbContex db) =>
        {
            var affected = await db.Pizzas
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();

            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeletePizza");
    }
}
