using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HotelManagementSystem.Models
{
    public class Billing
    {
        [Key]
        public int bill_id { get; set; }

        public int? user_id { get; set; }
        public int booking_id { get; set; }

        public string guest_name { get; set; }
        public int room_number { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? total_amount { get; set; }

        public string payment_type { get; set; }
        public string payment_status { get; set; }
        public DateTime bill_date { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal refund_amount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal cancle_charge { get; set; }

        public string refund_status { get; set; }

        // 🔽 IGNORE VALIDATION
        [ValidateNever] public User user { get; set; }
        [ValidateNever] public Booking booking { get; set; }
    }
}
