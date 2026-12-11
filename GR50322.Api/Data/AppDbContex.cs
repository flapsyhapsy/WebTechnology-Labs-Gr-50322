
using GR50322.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GR50322.Api.Data
{
    public class AppDbContex : DbContext
    {
        public AppDbContex(DbContextOptions<AppDbContex> opt):base(opt)
        {   }
        public DbSet<Pizza> Pizzas { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
