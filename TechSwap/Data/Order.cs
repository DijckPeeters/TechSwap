using Microsoft.UI.Xaml.Controls;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSwapApp.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        [ForeignKey("Buyer")]
        public int BuyerId { get; set; }
        public User Buyer { get; set; }

        [ForeignKey("Technician")]
        public int TechnicianId { get; set; }
        public User Technician { get; set; }

        public decimal TotalSwapCredits { get; set; }
        public string Status { get; set; }
        public string CancellationReason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Review Review { get; set; }
    }
}