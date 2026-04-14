using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementSystem.Models
{
    public class Review
    {
        [Key]
        public int review_id { get; set; }

        [Required]
        public int booking_id { get; set; }
        [ForeignKey("booking_id")]
        public Booking booking { get; set; }

        [Required]
        public int hotel_id { get; set; }
        [ForeignKey("hotel_id")]
        public Hotel hotel { get; set; }

        [Required]
        public int user_id { get; set; }
        [ForeignKey("user_id")]
        public User user { get; set; }

        [Required]
        [Range(1, 5)]
        public int rating { get; set; }

        [Required]
        public string comment { get; set; }

        public DateTime created_at { get; set; } = DateTime.Now;
    }
}
