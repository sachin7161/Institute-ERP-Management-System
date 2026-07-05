using ERPSystem.Models;
using ERPSystem.ViewModel;
using ERPSystem_Dtos;
using ERPSystem_Services.Implementations;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Runtime.ConstrainedExecution;
using System.Security.Claims;
//using Newtonsoft.Json;

namespace ERPSystem.Controllers
{
    
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IEmployeeEmailService _employeeEmailService;
        private readonly IExtraServices _extraServices;
        private readonly IEmployeeService employeeService;
        private readonly ICityService cityService;
        private readonly IBrancheService brancheService;
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> signInManager;
        RoleManager<IdentityRole> roleManager;
        public AccountController(IBrancheService brancheService,ICityService cityService,IEmployeeService employeeService,IAccountService accountService, IEmployeeEmailService employeeEmailService, IExtraServices extraServices, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole>roleManager)
        {
            _accountService = accountService;
            _employeeEmailService = employeeEmailService;
            _extraServices = extraServices;
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.roleManager = roleManager;
            this.employeeService = employeeService;
            this.cityService = cityService;
            this.brancheService= brancheService;
        }
        public async Task< IActionResult> Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(EmployeeLoginDto e)
        {
            EmployeeDetailsDto emp = await _accountService.EmployeeLogin(e);


        
            if (emp != null)
            {
                //HttpContext.Session.SetString("employee",JsonConvert.SerializeObject(emp));
                string url = "";
                
                    url = "/Dashboard/Index";
                
                return Redirect(url);
            }
            else
            {
                ViewBag.msg = "Invalid Employee code and Password";
                ModelState.Clear();
                return View();
            }

        }

        //public async Task<IActionResult> Logout()
        //{
        //    HttpContext.Session.Clear();
        //    return RedirectToAction("Index");
        //}
        public async Task<IActionResult> ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            UserDto e = await _employeeEmailService.GetEmployeeByEmail(email);
            if (e == null)
            {
                ViewBag.errormsg = "User with given email address is not found";
            }
            else
            {
                string url = $"https://localhost:7251/Account/SetNewPassword/{e.Id}";
                string message = $"<h2>Dear {e.UserName},</h2><p>Your forgot password link is </p><br/><br/><h4><a href='{url}' target='_blank'>{url}</a></h4>";
                EmailDto em = new EmailDto()
                {
                    EmployeeName = e.UserName,
                    EmailAddress = e.Email,
                    Subject = "Forgot password link",
                    Message = message
                };

                await _extraServices.SendMail(em);
                ViewBag.msg = "forgot password link has sent on registered email address";
            }
            return View();
        }

        public async Task<IActionResult> SetNewPassword(string id)
        {
            UserDto e = await _employeeEmailService.GetEmployeeById(id);

            EmployeeNewPasswordDto m = new EmployeeNewPasswordDto()
            {
                Id = e.Id,
                EmailAddress = e.Email
            };
            return View(m);
        }

        public async Task<IActionResult> ChangePassword()
        {
            return View();
        }


        [HttpPost]

        public async Task<IActionResult> ChangePassword(ChangePasswordDto cp)
        {
            if (!ModelState.IsValid)
            {
                return View(cp);
            }
           
            var userid = userManager.GetUserId(User);
            var user = await userManager.FindByIdAsync(userid);

            if (user != null)
            {
                bool isvalid = await userManager.CheckPasswordAsync(user, cp.CurrentPassword);
                if (!isvalid)
                {
                    ViewBag.errormsg = "Current Password not Match";
                    return View(cp);
                }
                user.PasswordHash = userManager.PasswordHasher
                .HashPassword(user, cp.Password);

               
                user.PasswordHash=userManager.PasswordHasher.HashPassword(user,cp.Password);
                var result=await userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    ViewBag.msg = "Password Update Successfully";
                }
                else
                {
                    ViewBag.msg = "!! Not Updated Password Successfully";
                }
            }
            else
            {
                ViewBag.errormsg = "User Not Found";
            }
            return View();
        }
        //[HttpPost]
        //public async Task<IActionResult> SetNewPassword(EmployeeNewPasswordDto p)
        //{

        //    if (p.NewPassword != p.ConfirmPassword)
        //    {
        //        ViewBag.errormsg = "New and Confirm password not matched";
        //    }
        //    else
        //    {
        //        EmployeeChangePasswordDto up = new EmployeeChangePasswordDto()
        //        {
        //            Id = p.Id,
        //            NewPassword = p.NewPassword
        //        };

        //        await _employeeEmailService.ChangeEmployeePassword(up);
        //        ModelState.Clear();
        //        ViewBag.msg = "New password set successfully";
        //    }

        //    UserDto u = await _employeeEmailService.GetEmployeeById(p.Id);

        //    EmployeeNewPasswordDto m = new EmployeeNewPasswordDto()
        //    {
        //        Id = u.Id,
        //        EmailAddress = u.Email
        //    };
        //    return View(m);
        //}


        [HttpPost]
        public async Task<IActionResult> SetNewPassword(EmployeeNewPasswordDto p)
        {
            if (p.NewPassword != p.ConfirmPassword)
            {
                ViewBag.errormsg = "New and Confirm password not matched";
                return View(p);
            }

            var user = await userManager.FindByIdAsync(p.Id);

            if (user == null)
            {
                ViewBag.errormsg = "User not found";
                return View(p);
            }

            user.PasswordHash = userManager.PasswordHasher
                .HashPassword(user, p.NewPassword);

            var result = await userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                ViewBag.msg = "New password set successfully";
            }
            else
            {
                ViewBag.errormsg = string.Join(", ",
                    result.Errors.Select(x => x.Description));
            }

            return View(p);
        }



        [HttpGet]
        public async Task<IActionResult> Registration()
        {
            List<CityDto> lst =
                await cityService.GetCities();

            List<BranchDto> blst =
                await brancheService.GetAllBranches();

            ViewBag.cities =
                new SelectList(lst, "CityId", "CityName");

            ViewBag.branches =
                new SelectList(blst, "BranchId", "BranchName");

            RegistrationViewModel model =
                new RegistrationViewModel();

            model.EmployeeCode =
                await _extraServices.GenerateEmployeeCode();

            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registration(RegistrationViewModel employee)
        {
            if (ModelState.IsValid)
            {
                string fileName = "";

               

                if (employee.ProfilePhoto != null)
                {
                    string folderPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/ProfilePhoto");

                    
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    
                    Random random = new Random();

                    int number = random.Next(1000, 9999);

                    
                    string extension = Path.GetExtension( employee.ProfilePhoto.FileName);

                    
                    string employeeName =employee.EmployeeName.Replace(" ", "");

                    
                    fileName =number + "_" +employeeName + extension;

                    string filePath = Path.Combine(folderPath, fileName);

                    using (FileStream stream =
                        new FileStream(filePath, FileMode.Create))
                    {
                        await employee.ProfilePhoto.CopyToAsync(stream);
                    }
                }

                var user = new ApplicationUser()
                {
                    UserName = employee.Username,
                    Email = employee.Username,
                    ProfilePhoto = fileName
                };

                IdentityResult result =
                    await userManager.CreateAsync( user,employee.Password);

                if (result.Succeeded)
                {
                    ApplicationUser u =await userManager.FindByEmailAsync(employee.Username);
                    EmployeeDto dto =
                        new EmployeeDto()
                        {
                            Id = u.Id,

                            EmployeeName =employee.EmployeeName,

                            Gender = employee.Gender,

                            MobileNumber = employee.MobileNumber,

                            BirthDate =employee.BirthDate,

                            AlternateNumber = employee.AlternateNumber,

                            CityId =employee.CityId,

                            EmployeeCode =await _extraServices.GenerateEmployeeCode(),

                            BranchId =
                                employee.BranchId,

                            ProfilePhoto =
                                fileName
                        };

                    int cnt =
                        await employeeService.AddEmployee(dto);

                    if (cnt > 0)
                    {
                        ViewBag.successmsg ="Employee Registration Successfully";

                        ModelState.Clear();

                        employee =new RegistrationViewModel();

                        employee.EmployeeCode = await _extraServices.GenerateEmployeeCode();
                    }
                    else
                    {
                        ViewBag.errormsg ="Employee Not Registered";
                    }
                }
                else
                {
                    foreach (var item in result.Errors)
                    {
                        ModelState.AddModelError("",item.Description);
                    }
                }
            }


            List<CityDto> lst =await cityService.GetCities();

            List<BranchDto> blst = await brancheService.GetAllBranches();

            ViewBag.cities =new SelectList(lst, "CityId", "CityName");

            ViewBag.branches =  new SelectList(blst, "BranchId", "BranchName");

            return View(employee);
        }


        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Login(LoginViewModel e)
        {
            if (ModelState.IsValid)
            {
                var result = await signInManager.PasswordSignInAsync(e.UserName, e.Password, true, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    ApplicationUser user =await userManager.FindByNameAsync(e.UserName);

                    if (await userManager.IsInRoleAsync(user, "SuperUser"))
                    {
                        return RedirectToAction(
                            "Roles",
                            "Roles",
                            new { area = "SuperUser" });
                    }
                    else if(await userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction(
                             "AddState",
                             "State",
                             new { area = "Admin" });
                    }
                    else if (await userManager.IsInRoleAsync(user, "Developer"))
                    {
                        return RedirectToAction(
                             "AddtrainingTopic",
                             "TrainingTopics",
                             new { area = "Developer" });
                    }
                    else if( await userManager.IsInRoleAsync(user, "Accountant"))
                    {
                        return RedirectToAction("AddStudentDetails", "StudentDetails", new { area = "Accountant" });
                    }
                    else if(await userManager.IsInRoleAsync(user, "Group Leader"))
                    {
                        return RedirectToAction("AddBatch", "Batch", new { area = "GroupLeader" });
                    }
                    else
                    {
                        return View();
                    }
                }
                else
                {
                    ViewBag.errormsg = "Invalid user name or password";
                    return View();
                }
            }
            else
            {
                return View();
            }
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return Redirect("/Account/Login");
        }



//--------------------------------------Roles---------------------------
        public async Task<IActionResult> Roles()
        {
            var roles = await roleManager.Roles.ToListAsync();
            List<ListRoleModel> lst = new List<ListRoleModel>();
            foreach (var r in roles)
            {
                List<UserInRoleViewModel> lstusers = new List<UserInRoleViewModel>();
                var users = await userManager.Users.ToListAsync();
                foreach (var ur in users)
                {
                    ApplicationUser u =await userManager.FindByNameAsync(ur.UserName);

                    var user = await userManager.IsInRoleAsync(u, r.Name);
                    if (user == true)
                    {
                        UserInRoleViewModel m = new UserInRoleViewModel()
                        {
                            UserName = ur.UserName,
                            Id = ur.Id,
                            IsActive = true
                        };
                        lstusers.Add(m);
                    }

                }

                lst.Add(new ListRoleModel()
                {
                    Id = r.Id,
                    Role = r.Name,
                    users = lstusers
                });
            }
            return View(lst);
        }
    }
}
