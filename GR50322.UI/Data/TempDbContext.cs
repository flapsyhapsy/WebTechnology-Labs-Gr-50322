using GR50322.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GR50322.UI.Data
{
    public class TempDbContext: DbContext
    {
        public TempDbContext(DbContextOptions<TempDbContext> opt) : base(opt)
        { }
        public DbSet<Pizza> Pizzas { get; set; }
        public DbSet<Category> Categories { get; set; }

    }
}
