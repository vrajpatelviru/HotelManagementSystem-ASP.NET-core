using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HotelManagementSystem.Models
{
    public class Booking
    {
        [Key]
        public int booking_id { get; set; }

        public int? user_id { get; set; }
        public int hotel_id { get; set; }
        public int room_id { get; set; }
        public int? unit_id { get; set; }

        public string guest_name { get; set; }
        public string guest_idproof { get; set; }
        public string guest_phone { get; set; }

        public DateTime? check_in { get; set; }
        public DateTime? check_out { get; set; }

        public string? status { get; set; }
        public string? payment_type { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? total_amount { get; set; }

        public DateTime created_at { get; set; }
        public int room_number { get; set; }

        public string? refund_request { get; set; } = "none";

        // 🔽 IGNORE VALIDATION FOR NAVIGATION PROPERTIES
        [ValidateNever] public User user { get; set; }
        [ValidateNever] public Hotel hotel { get; set; }
        [ValidateNever] public Room room { get; set; }
        [ValidateNever] public RoomUnit unit { get; set; }
        [ValidateNever] public ICollection<Billing> billings { get; set; }
        [ValidateNever] public ICollection<Refunds> refunds { get; set; }
    }
}
