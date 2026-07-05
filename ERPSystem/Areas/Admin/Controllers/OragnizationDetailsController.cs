using ERPSystem_Dtos;
using ERPSystem_Services.Implementations;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;

namespace ERPSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OragnizationDetailsController : Controller
    {
        public readonly IOragnizationDetailsService organizationDetailService;
        IWebHostEnvironment _env;

        public OragnizationDetailsController(IOragnizationDetailsService organizationDetailService, IWebHostEnvironment env)
        {
            this.organizationDetailService = organizationDetailService;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["organization"] = await organizationDetailService.GetAllDetails();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(OragnizationDetailDto or, IFormFile[] logo)
        {
            string folder = _env.WebRootPath + "/Logo/" + or.OragnizationName;

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            string data = "";
            int i = 1;

            foreach (IFormFile f in logo)
            {
                string imgname = i + Path.GetExtension(f.FileName);
                string imgpath = folder + "/" + imgname;

                FileStream fs = new FileStream(imgpath, FileMode.Create);
                f.CopyTo(fs);

                data += "," + imgname;
                fs.Close();
                i++;
            }
            data = data.Substring(1, data.Length - 1);
            or.Logo = data;

            int organization = await organizationDetailService.AddDetail(or);
            ModelState.Clear();
            ViewData["organization"] = await organizationDetailService.GetAllDetails();
            ViewBag.msg = "Organization Added Successfully";
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetOrgnizationDetails()
        {
            List<OragnizationDetailDto> lst = await organizationDetailService.GetAllDetails();
            return Json(lst);
        }

        [HttpGet]
        public async Task<JsonResult> GetOrgnizationDetail(int id)
        {
            OragnizationDetailDto organization = await organizationDetailService.GetDetail(id);
            return Json(organization);
        }

        [HttpPost]
        public async Task<JsonResult> UpdateOrgnizationDetails([FromBody] OragnizationDetailDto or, IFormFile[] logo)
        {
            OragnizationDetailDto existing = await organizationDetailService.GetDetail(or.OragnizationId);

            string folder = _env.WebRootPath + "/Logo/" + or.OragnizationName;

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string data = "";
            int i = 1;

            if (logo != null && logo.Length > 0 && logo[0].Length > 0)
            {
                foreach (IFormFile f in logo)
                {
                    string imgname = i + Path.GetExtension(f.FileName);
                    string imgpath = folder + "/" + imgname;

                    using (FileStream fs = new FileStream(imgpath, FileMode.Create))
                    {
                        await f.CopyToAsync(fs);
                    }

                    data += "," + imgname;
                    i++;
                }

                data = data.Substring(1);

                or.Logo = data;
            }
            else
            {
                or.Logo = existing.Logo;
            }

            int res = await organizationDetailService.UpdateDetail(or);
            return Json(res);
        }


        [HttpPost]
        public async Task<JsonResult> DeleteOrgnizationDetails(int id)
        {
            int res = await organizationDetailService.DeleteDetail(id);
            return Json(res);
        }
    }
}


