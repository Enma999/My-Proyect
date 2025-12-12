using Microsoft.EntityFrameworkCore;
using PizzaSystem.Models.Entities;
using Route = PizzaSystem.Models.Entities.Route;

namespace PizzaSystem.API.Data
{
    public class PizzaSystemDbContext : DbContext
    {
        public PizzaSystemDbContext(DbContextOptions<PizzaSystemDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Pizza> Pizzas { get; set; }
        public DbSet<Combo> Combos { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Route> Routes { get; set; }

    }
}
