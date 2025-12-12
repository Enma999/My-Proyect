using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaSystem.Models.Entities
{
    public class Promotion
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal DiscountPercent { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsValid()
        {
            return DateTime.Now >= StartDate && DateTime.Now <= EndDate;
        }
    }
}
