using GR50322.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connString = builder.Configuration.GetConnectionString("Default");

builder.Services.AddDbContext<AppDbContex>(opt =>
    opt.UseSqlite(connString));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.MapStaticAssets();

app.UseAuthorization();

app.MapControllers()
    .WithStaticAssets();

app.MapPizzaEndpoints();

var scope = app.Services.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<AppDbContex>();
await DbInitializer.PopulateAsync(db);

db.Dispose();
scope.Dispose();

app.Run();
