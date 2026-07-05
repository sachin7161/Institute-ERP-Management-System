using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace ERPSystem.Controllers.Admin
{
    [Area("Admin")]
    public class EnquiryForsController : Controller
    {

        private readonly IEnquiryForsService _EnquiryForservice;
       

        public EnquiryForsController(IEnquiryForsService enquiryFors)
        {
           _EnquiryForservice = enquiryFors;
        }

        public async Task<IActionResult> AddEnquiryFor()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> AddEnquiryFor(EnquiryForDto enquiryD)
        {
           int res=await _EnquiryForservice.AddEnquiry(enquiryD);
            if (res == 0)
            {
                ViewBag.errormsg = "!! Not Added Enquiry";
            }
            else
            {
                ViewBag.msg = " Enquiry Added Successfully";
            }
            return View(new EnquiryForDto());
        }

       
        [HttpGet]
        public async Task<JsonResult> GetEnquiry()
        {
            List<EnquiryForDto>lst=await _EnquiryForservice.GetAllEnquiryFor();
            return Json(lst);
        }

       
        [HttpGet]
        public async Task<JsonResult> GetEnquiryById(int id)
        {
            EnquiryForDto res = await _EnquiryForservice.GetEnquiryFor(id);
            return Json(res);
        }

      
       

     

        [HttpPost]
        public async Task<JsonResult> UpdateEnquiry([FromBody] EnquiryForDto model)
        {
            int res=await _EnquiryForservice.UpdateEnquiry(model);
            return Json(res);
           
        }


        [HttpPost]
        public async Task<JsonResult> DeleteEnquiry(int id)
        {
            int res = await _EnquiryForservice.DeleteEnquiry(id);
            return Json(res);
        }
    }
}