using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PizzaSystem.Models.Entities
{
    public enum PizzaSize { Pequeña, Mediana, Grande, Familiar }
    public class Order
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }
        public int? PizzaId { get; set; }
        [ForeignKey("PizzaId")]
        public Pizza? Pizza { get; set; }
        public int? ComboId { get; set; }
        [ForeignKey("ComboId")]
        public Combo? Combo { get; set; }
        public string? CardNumber { get; set; } // 16 dígitos
        public string? CardExpiryDate { get; set; } // MM/YY
        public string? CardCVV { get; set; } // 3 o 4 dígitos
        public int? RouteId { get; set; }
        [ForeignKey("RouteId")]
        public Route? Route { get; set; }
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
        public PizzaSize Size { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public bool IsDelivery { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? PromoCode { get; set; }
        public bool IsPaid { get; set; }
        public List<Order>? Orders { get; set; }
        public Order()
        {
            Date = DateTime.Now;
        }
    }
}
