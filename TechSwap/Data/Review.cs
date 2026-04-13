using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSwapApp.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        [ForeignKey("Order")]
        public int OrderId { get; set; }
        public Order Order { get; set; }

        [ForeignKey("Buyer")]
        public int BuyerId { get; set; }
        public User Buyer { get; set; }

        [ForeignKey("Technician")]
        public int TechnicianId { get; set; }
        public User Technician { get; set; }

        public int Rating { get; set; }
        public string TechnicalReview { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}