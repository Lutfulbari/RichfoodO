using System;
using System.Collections.Generic;

namespace Richfood.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public decimal Total { get; set; }
        public string Status { get; set; }

        // Payment information
        public PaymentMethod PaymentMethod { get; set; }
        public string PaymentReference { get; set; }

        public ICollection<OrderItem> Items { get; set; }
    }

    public enum PaymentMethod
    {
        Unknown = 0,
        CashOnDelivery = 1,
        bKash = 2,
        Stripe = 3,
        PayPal = 4
    }
}
