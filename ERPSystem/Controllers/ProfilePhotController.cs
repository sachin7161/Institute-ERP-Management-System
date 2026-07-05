using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
//using Newtonsoft.Json;

namespace ERPSystem.Controllers
{
    public class ProfilePhotController : Controller
    {
        private readonly IProfileService _profileService;

        public ProfilePhotController(IProfileService profileService)
        {
            _profileService = profileService;
        }


        public IActionResult Index()
        {
            //var emp = JsonConvert.DeserializeObject<EmployeeDetailsDto>(
            // HttpContext.Session.GetString("employee"));

            //ViewBag.EmployeeId = emp.EmployeeId;
            //ViewBag.EmployeeName = emp.EmployeeName;
            return View();
        }

        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            string userName = User.Identity.Name;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            string oldPhotoPath = "";

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                await con.OpenAsync();

                SqlCommand cmd = new SqlCommand(
                    "SELECT ProfilePhoto FROM AspNetUsers WHERE Id=@id", con);

                cmd.Parameters.AddWithValue("@id", userId);

                var result = await cmd.ExecuteScalarAsync();

                if (result != null)
                {
                    oldPhotoPath = result.ToString();
                }
            }


            if (!string.IsNullOrEmpty(oldPhotoPath))
            {
                string oldFullPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    oldPhotoPath.TrimStart('/')
                );

                if (System.IO.File.Exists(oldFullPath))
                {
                    System.IO.File.Delete(oldFullPath);
                }
            }


            string extension = Path.GetExtension(file.FileName);
            string cleanName = userName.Replace(" ", "");
            string unique = Guid.NewGuid().ToString().Substring(0, 4);

            string fileName = $"{cleanName}_{unique}{extension}";

            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ProfilePhoto");
            string filePath = Path.Combine(folderPath, fileName);

            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            string dbPath = "/ProfilePhoto/" + fileName;


            ChangeProfilePhotoDto dto = new ChangeProfilePhotoDto()
            {
                UserId = userId,
                PhotoUrl = dbPath
            };

            int resultUpdate = await _profileService.ChangeProfilePhoto(dto);

            if (resultUpdate > 0)
            {
                TempData["msg"] = "Photo updated successfully";
            }
            else
            {
                TempData["errormsg"] = "Database update failed";
            }

            return RedirectToAction("Index");
        }
    }
}
