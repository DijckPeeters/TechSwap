using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSwapApp.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [ForeignKey("Technician")]
        public int TechnicianId { get; set; }
        public User Technician { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Category { get; set; }

        public string TechnicalDescription { get; set; }
        public string ConditionStatus { get; set; }
        public string BatteryCondition { get; set; }
        public int RepairTimeDays { get; set; }
        public decimal PriceSwapCredits { get; set; }
        public int Stock { get; set; } = 1;
        public string InspectionStatus { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Order> Orders { get; set; }
    }
}