using System.ComponentModel.DataAnnotations;

namespace HotelManagementSystem.Models
{
    public class Admin
    {
        [Key]
        public int admin_id { get; set; }

        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }

        public DateTime create_at { get; set; }

        // ✅ Admin owns many hotels
        public ICollection<Hotel> hotels { get; set; }
    }
}
