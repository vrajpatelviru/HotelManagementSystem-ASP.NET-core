using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementSystem.Models
{
    public class Feedback
    {
        [Key] // ✅ PRIMARY KEY
        public int feedback_id { get; set; }

        [Required]
        public int user_id { get; set; }   // ✅ FOREIGN KEY

        [ForeignKey(nameof(user_id))]
        public User user { get; set; }

        [Required]
        public string message { get; set; }

        public string? admin_response { get; set; }

        public DateTime created_at { get; set; } = DateTime.Now;
    }
}
