using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementSystem.Models
{
    public class RoomUnit
    {
        [Key]
        public int unit_id { get; set; }

        public int hotel_id { get; set; }
        public int room_id { get; set; }

        public int room_number { get; set; }
        public string status { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }

        [ForeignKey("hotel_id")]
        public Hotel hotel { get; set; }

        [ForeignKey("room_id")]
        public Room room { get; set; }

        public ICollection<Booking> bookings { get; set; }
    }
}
