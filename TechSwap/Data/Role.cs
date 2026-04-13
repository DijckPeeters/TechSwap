using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Windows.System;

namespace TechSwapApp.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        public string RoleName { get; set; }

        public ICollection<User> Users { get; set; }
    }
}