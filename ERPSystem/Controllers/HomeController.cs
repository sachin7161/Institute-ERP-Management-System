using ERPSystem.Models;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ERPSystem.Controllers
{
    public class HomeController : Controller
    {
        //private readonly IAccountService _accountService;
        //private readonly IEmployeeEmailService _employeeEmailService;
        //private readonly IExtraServices _extraServices;
        //private readonly IEmployeeService employeeService;
        //private readonly ICityService cityService;
        //private readonly IBrancheService brancheService;
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> signInManager;
        RoleManager<IdentityRole> roleManager;
        public HomeController( UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                ApplicationUser user =
                    await userManager.FindByNameAsync(User.Identity.Name);

                if (await userManager.IsInRoleAsync(user, "SuperUser"))
                {
                    return RedirectToAction(
                        "Roles",
                        "Roles",
                        new { area = "SuperUser" });
                }

                else if (await userManager.IsInRoleAsync(user, "Admin"))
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

                else if (await userManager.IsInRoleAsync(user, "Accountant"))
                {
                    return RedirectToAction(
                        "AddStudentDetails",
                        "StudentDetails",
                        new { area = "Accountant" });
                }
            }

            return RedirectToAction("Login", "Account");
        }
         

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
