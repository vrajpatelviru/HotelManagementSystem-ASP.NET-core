using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelManagementSystem.Models
{
    public class User
    {
        [Key]
        public int user_id { get; set; }

        public string name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string id_proof { get; set; }
        public string password { get; set; }
        public string role { get; set; }
        public DateTime create_at { get; set; }
        public string? remember_token { get; set; }

        public ICollection<Booking> bookings { get; set; }
        public ICollection<Billing> billings { get; set; }
    }
}

