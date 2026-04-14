using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    public class HotelsController : Controller
    {
        private readonly AppDbContext _db;
        

        public HotelsController(AppDbContext db)
        {
            _db = db; 
           
        }

        [Route("admin/hotels")]
        public IActionResult Index()
        {
            var hotels = _db.Hotels.ToList();
            return View("~/Views/Admin/Hotels/Index.cshtml",hotels);
        }

        //add hotel

        [HttpPost]
        [Route("admin/hotels/add")]
        public IActionResult Add(
    string name,
    string location,
    string address,
    string description,
    IFormFile hotel_image)
        {
            string imageName = "";

            if (hotel_image != null && hotel_image.Length > 0)
            {
                string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/hotels");

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                imageName = Guid.NewGuid().ToString() + Path.GetExtension(hotel_image.FileName);
                string filePath = Path.Combine(uploadPath, imageName);

                using var stream = new FileStream(filePath, FileMode.Create);
                hotel_image.CopyTo(stream);
            }

            var hotel = new Hotel
            {
                name = name,
                location = location,
                address = address,
                description = description,
                hotel_image = imageName,
                owner_id = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value),
                rateing = 4.3m,
                create_at = DateTime.Now
            };

            _db.Hotels.Add(hotel);
            _db.SaveChanges();

            TempData["Msg"] = "Hotel Added Successfully";
            return RedirectToAction("Index");
        }


        //update hotel
        [HttpPost]
        [Route("admin/hotels/update")]

        public IActionResult Update(int hotel_id, string name, string location, string address, string description)
        {
            var hotel = _db.Hotels.Find(hotel_id);
            if (hotel == null)
            {
                TempData["Msg"] = "Hotel Not Found";
                return RedirectToAction("Index");
            }

            if (!string.IsNullOrEmpty(name)) hotel.name = name;
            if (!string.IsNullOrEmpty(location)) hotel.location = location;
            if (!string.IsNullOrEmpty(address)) hotel.address = address;
            if (!string.IsNullOrEmpty(description)) hotel.description = description;

            _db.SaveChanges();
            TempData["Msg"] = "Hotel Updated ";
            return RedirectToAction("Index");
        }

        //delete hotel
        [HttpPost]
        [Route("admin/hotels/delete")]

        public IActionResult Delete(int hotel_id)
        {
            var hotel = _db.Hotels.Find(hotel_id);

            if(hotel != null)
            {
                _db.Hotels.Remove(hotel);
                _db.SaveChanges();
                TempData["Msg"] = "Hotel Deleted";
            }
            return RedirectToAction("Index");
        }        
    }
}
