using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementSystem.Models
{
    public class Hotel
    {
        [Key]
        public int hotel_id { get; set; }

        public string name { get; set; }
        public string location { get; set; }
        public string address { get; set; }
        public string description { get; set; }
        public string hotel_image { get; set; }

        // 🔑 FK → Admin
        public int owner_id { get; set; }

        [Column(TypeName = "decimal(3,1)")]
        public decimal rateing { get; set; }

        public DateTime create_at { get; set; }

        // ✅ Admin owns hotel
        [ForeignKey("owner_id")]
        public Admin owner { get; set; }

        public ICollection<Room> rooms { get; set; }
        public ICollection<RoomUnit> room_units { get; set; }
    }
}
