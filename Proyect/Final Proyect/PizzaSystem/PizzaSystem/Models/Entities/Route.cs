using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaSystem.Models.Entities
{
    public class Route
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DriverName { get; set; }

        public List<Order> Orders { get; set; } = new List<Order>();
        public List<Route>? Routes { get; set; }
        public Route()
        {
            
        }
    }
}
