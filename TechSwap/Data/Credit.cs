using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSwapApp.Models
{
    public class Credit
    {
        [Key]
        public int CreditId { get; set; }

        [ForeignKey("FromUser")]
        public int? FromUserId { get; set; }
        public User FromUser { get; set; }

        [ForeignKey("ToUser")]
        public int? ToUserId { get; set; }
        public User ToUser { get; set; }

        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}