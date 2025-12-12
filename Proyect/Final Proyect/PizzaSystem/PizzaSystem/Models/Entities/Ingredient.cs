using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace PizzaSystem.Models.Entities
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        [JsonIgnore]
        public List<Pizza> Pizzas { get; set; } = new List<Pizza>();

        [JsonIgnore]
        public List<Order> Orders { get; set; } = new List<Order>();
        public Ingredient()
        {
            
        }
    }
}
