using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using SOOQ2025.Models;
using SOOQ2025.ViewModel;

namespace SOOQ2025.Controllers
{
    public class RolesController : Controller
    {
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<User> userManager;

        public RolesController(RoleManager<IdentityRole> roleManager, UserManager<User> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var roles = await roleManager.Roles.ToListAsync();
            return View(roles);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return View();
            }

            var role = new IdentityRole { Name = name };
            var result = await roleManager.CreateAsync(role);
            if (result.Succeeded)
            {

                return RedirectToAction("Index");
            }
            return View(model: name);
        }

        public async Task<IActionResult> Manage(string userid)
        {
            Console.WriteLine("XCCCCCCCCsssssssssssss"+userid);
            if (string.IsNullOrEmpty(userid))
            {
                TempData["error"] = "ادخل رقم المستخدم";
                return RedirectToAction("Index", "Account");
            }
            var user = await userManager.FindByIdAsync(userid);
            //var user = await userManager.FindByIdAsync(userid);
            if (user == null)
            {
                TempData["error"] = "لا يوجد مستخدم بهذا الرقم";
                return RedirectToAction("Index", "Account");
            }

            var userRoles = new UsersRolesVM
            {
                UserId = user.Id,
                FullName = user.Fullname,
                Email = user.Email,
            };

            var allRoles = await roleManager.Roles.ToListAsync();
            var rolesList = new List<RoleVM>();
            foreach (var role in allRoles)
            {
                if (await userManager.IsInRoleAsync(user, role.Name))
                {
                    rolesList.Add(new RoleVM
                    {
                        Id = role.Id,
                        Name = role.Name,
                        Checked = true
                    });
                }
                else
                {
                    rolesList.Add(new RoleVM
                    {
                        Id = role.Id,
                        Name = role.Name,
                        Checked = false
                    });
                }
            }

            userRoles.Roles = rolesList;
            return View(userRoles);
        }

        [HttpPost]
        public async Task<IActionResult> Manage(UsersRolesVM userRoles)
        {
            if (userRoles == null)
            {
                TempData["error"] = "الرجاء ادخال كل البيانات";
                return View();
            }

            var user = await userManager.FindByIdAsync(userRoles.UserId);

            foreach (var r in userRoles.Roles)
            {
                if (await userManager.IsInRoleAsync(user, r.Name))
                {
                    var del = await userManager.RemoveFromRoleAsync(user, r.Name);
                }
            }

            var checkedList = userRoles.Roles.Where(s => s.Checked == true).ToList();
            var addToRole = await userManager.AddToRolesAsync(user, checkedList.Select(s => s.Name));


            return RedirectToAction("Index", "Account");
        }
    }
}
