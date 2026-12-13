using GR50322.Api.Data;
using GR50322.Domain.Entities;
using GR50322.Domain.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

public static class PizzaEndpoints
{
    public static void MapPizzaEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Pizza").WithTags(nameof(Pizza));

        group.MapGet("/", GetAllPizzasAsync)
             .WithName("GetAllPizzas");

        group.MapGet("/{id}", async Task<Results<Ok<ResponseData<Pizza>>, NotFound<ResponseData<Pizza>>>> (int id, AppDbContex db) =>
        {
            var model = await db.Pizzas
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (model is null)
            {
                return TypedResults.NotFound(new ResponseData<Pizza>
                {
                    Success = false,
                    ErrorMessage = "Объект не найден"
                });
            }

            return TypedResults.Ok(new ResponseData<Pizza>
            {
                Data = model,
                Success = true
            });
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
            return TypedResults.Created($"/api/Pizza/{pizza.Id}", pizza);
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

        group.MapPost("/{id}", async Task<Results<Ok, NotFound, BadRequest<string>>> (
            int id,
            IFormFile image,
            AppDbContex db,
            IWebHostEnvironment env,
            HttpRequest request) =>
        {
            var pizza = await db.Pizzas.FindAsync(id);
            if (pizza is null)
            {
                return TypedResults.NotFound();
            }

            if (image is null || image.Length == 0)
            {
                return TypedResults.BadRequest("Файл изображения не передан");
            }

            var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
            var imagesPath = Path.Combine(webRoot, "Images");
            Directory.CreateDirectory(imagesPath);

            var randomName = Path.GetRandomFileName();
            var extension = Path.GetExtension(image.FileName);
            var fileName = Path.ChangeExtension(randomName, extension);
            var filePath = Path.Combine(imagesPath, fileName);

            await using var stream = File.OpenWrite(filePath);
            await image.CopyToAsync(stream);

            var host = $"{request.Scheme}://{request.Host}";
            pizza.Image = $"{host}/Images/{fileName}";
            await db.SaveChangesAsync();

            return TypedResults.Ok();
        })
        .DisableAntiforgery()
        .WithName("SavePizzaImage");
    }

    public static async Task<Ok<ResponseData<ProductListModel<Pizza>>>> GetAllPizzasAsync(
        AppDbContex db,
        string? category = null,
        int pageNo = 1,
        int pageSize = 3)
    {
        var query = db.Pizzas
            .Include(pizza => pizza.Category)
            .Where(pizza => string.IsNullOrEmpty(category) ||
                        (pizza.Category != null && pizza.Category.NormalizedName == category));

        var totalCount = await query.CountAsync();
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)pageSize);

        if (pageNo < 1) pageNo = 1;
        if (pageNo > totalPages) pageNo = totalPages;

        var pizzas = await query
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var listData = new ProductListModel<Pizza>
        {
            Items = pizzas,
            CurrentPage = pageNo,
            TotalPages = totalPages
        };

        var response = new ResponseData<ProductListModel<Pizza>>
        {
            Data = listData,
            Success = pizzas.Count > 0,
            ErrorMessage = pizzas.Count > 0 ? null : "Нет объектов в выбранной категории"
        };

        return TypedResults.Ok(response);
    }
}