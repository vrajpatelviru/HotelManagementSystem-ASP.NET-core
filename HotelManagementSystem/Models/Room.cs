using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementSystem.Models
{
    public class Room
    {
        [Key]
        public int room_id { get; set; }

        public int hotel_id { get; set; }

        public string type_name { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal price { get; set; }

        public int capacity { get; set; }
        public int total_room { get; set; }
        public int booked_room { get; set; }
        public int maintenance_room { get; set; }
        public string room_image { get; set; }

        [ForeignKey("hotel_id")]
        public Hotel hotel { get; set; }

        public ICollection<RoomUnit> room_units { get; set; }
        public ICollection<Booking> bookings { get; set; }
    }
}
