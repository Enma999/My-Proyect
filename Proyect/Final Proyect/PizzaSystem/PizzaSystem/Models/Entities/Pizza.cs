using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaSystem.Models.Entities
{
    public class Pizza
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Ingredients { get; set; }
        public string Description { get; set; }
        // Usamos 'decimal' que coincide con tu modelo de entidad
        public decimal Price { get; set; }
        public decimal PriceTotal { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }
        public Pizza()
        {
            Price = 0.00M;
            PriceTotal = 0.00M;
        }

    }
}
