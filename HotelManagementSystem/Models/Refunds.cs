using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementSystem.Models
{
    public class Refunds
    {
        [Key]
        public int refund_id { get; set; }

        public int booking_id { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal refund_amount { get; set; }
        public string refund_reason { get; set; }
        public int? processed_by { get; set; }

        [ForeignKey("booking_id")]
        public Booking booking { get; set; }
    }
}
