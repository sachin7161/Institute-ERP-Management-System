using ERPSystem.Models;
using ERPSystem.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERPSystem.Areas.SuperUser.Controllers
{
    [Area("SuperUser")]

    public class RolesController : Controller
    {
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> signInManager;
        RoleManager<IdentityRole> roleManager;

        public RolesController(UserManager<ApplicationUser> userManager,
 SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.roleManager = roleManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AddRoles()
        {
            return View();
        }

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
                    ApplicationUser u = await userManager.FindByNameAsync(ur.UserName);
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

        public async Task<IActionResult> CreateRole()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole(RoleModel r)
        {
            var rl = await roleManager.FindByNameAsync(r.RoleName);
            if (rl != null)
            {
                ViewBag.errormsg = $"Role {r.RoleName} is already exists";
            }
            else
            {
                var role = new IdentityRole()
                {
                    Name = r.RoleName
                };
                var result = await roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    ModelState.Clear();
                    ViewBag.successmsg = "Role Created Successfully";
                }
                else
                {
                    ViewBag.errormsg = "Error!!";
                }

            }
            return View();
        }


        public async Task<IActionResult> AddUsersInRole(string id)
        {
            List<ApplicationUser> users = await userManager.Users.ToListAsync();
            IdentityRole role = await roleManager.FindByIdAsync(id);
            List<UserInRoleViewModel> lst = new List<UserInRoleViewModel>();
            foreach (var u in users)
            {
                ApplicationUser user = await userManager.FindByNameAsync(u.UserName);
                var ispresent = await userManager.IsInRoleAsync(user, role.Name);
                UserInRoleViewModel ur = new UserInRoleViewModel()
                {
                    Id = u.Id,
                    UserName = u.UserName
                }
                ;
                if (ispresent)
                {
                    ur.IsActive = true;

                }
                else
                {
                    ur.IsActive = false;
                }
                lst.Add(ur);
            }
            ListRoleModel r = new ListRoleModel()
            {
                Id = role.Id,
                Role = role.Name,
                users = lst

            };
            return View(r);
        }


        [HttpPost]

        public async Task<IActionResult> AddUsersInRole(ListRoleModel r)
        {
            IdentityRole role = await roleManager.FindByNameAsync(r.Role);
            foreach (var u in r.users)
            {
                ApplicationUser user = await userManager.FindByNameAsync(u.UserName);
                if (u.IsActive)
                {
                    var ispresent = await userManager.IsInRoleAsync(user, role.Name);
                    if (!ispresent)
                    {
                        var result = await userManager.AddToRoleAsync(user, role.Name);

                    }
                }
                else
                {
                    var ispresent = await userManager.IsInRoleAsync(user, role.Name);
                    if (ispresent)
                    {
                        var result = await userManager.RemoveFromRoleAsync(user, role.Name);
                    }
                }
            }

            return Redirect("/SuperUser/Roles/Roles");
        }


        public async Task<IActionResult> Users()
        {
            var lst = await userManager.Users.ToListAsync();
            List<EmployeeListModel> data = new List<EmployeeListModel>();
            foreach (var u in lst)
            {

                List<RoleModel> roles = new List<RoleModel>();
                var roledata = await roleManager.Roles.ToListAsync();
                foreach (var r in roledata)
                {
                    var ispresent = await userManager.IsInRoleAsync(u, r.Name);
                    if (ispresent)
                    {
                        roles.Add(new RoleModel() { RoleName = r.Name, IsActive = true });
                    }
                }
                EmployeeListModel e = new EmployeeListModel()
                {
                    Id = u.Id,
                    EmailAddress = u.Email,
                    UserName = u.UserName,
                    Roles = roles
                };
                data.Add(e);
            }
            return View(data);
        }

    }
}
