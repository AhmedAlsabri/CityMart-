using SOOQ2025.Models;
using SOOQ2025.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace doctor.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        public async Task<IActionResult> Index()
        {
            var usrs = await userManager.Users.ToListAsync();
            List<UserVM> userViewM = new List<UserVM>();
            foreach (var user in usrs)
            {
                userViewM.Add(new UserVM
                {
                    
                    Id = user.Id,
                    Fullname = user.Fullname,
                    //UserName = user.UserName,
                    Email = user.Email,
                    //Address = user.Address,
                    IsActive = user.IsActive,
                });
            }
            return View(userViewM);
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(loginVM);
                }
                var resu = await signInManager.PasswordSignInAsync(loginVM.Email, loginVM.Password, loginVM.RememberMe, false);
                if (resu.Succeeded)
                {
                    var getUer = await userManager.FindByNameAsync(loginVM.Email);
                    if (getUer != null)
                    {
                        var isAdmin = await userManager.IsInRoleAsync(getUer, "Admin");
                        if (!isAdmin)
                        {
                            TempData["error"] = "ليس لديك الصلاحية لدخول ";
                            return View(loginVM);
                        }
                    }
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["error"] = "خطاء في الايميل او كلمة السر";
                    return View(loginVM);
                }
            }
            catch (Exception ex)
            {
                return View(loginVM);
            }
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(UserVM usersVM)
        {
            try
            {
                var checkaUserEmail = await userManager.FindByEmailAsync(usersVM.Email);
                if (checkaUserEmail != null)
                {
                    ModelState.AddModelError("Email", "الايميل موجود مسبقا قم بادخال ايميل اخر");
                }
                //if (!ModelState.IsValid)
                //{
                //    return View(usersVM);
                //}
                var users = new User
                {
                    Fullname = usersVM.Fullname,
                    Email = usersVM.Email,
                    //Address = usersVM.Address,
                    UserName = usersVM.Email,

                };
                var result = await userManager.CreateAsync(users, usersVM.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction("Login", "Account");
                }
                else
                {

                    ModelState.AddModelError(string.Empty, "خظاء عند الانشاء");

                    return View(usersVM);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View(usersVM);
            }
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(UserVM usersVM)
        {
            try
            {

                var checkaUserEmail = await userManager.FindByEmailAsync(usersVM.Email);
                if (checkaUserEmail != null)
                {
                    ModelState.AddModelError("Email", "الايميل موجود مسبقا قم بادخال ايميل اخر");
                }
                //if (!ModelState.IsValid)
                //{
                //    return View(usersVM);
                //}
                var users = new User
                {                     
                    Fullname = usersVM.Fullname,
                    Email = usersVM.Email,
                    UserName = usersVM.Email,
                };
                var result = await userManager.CreateAsync(users, usersVM.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Account");
                }
                else
                {
                    TempData["error"] = "خظاء عند الانشاء";
                    return View(usersVM);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View(usersVM);
            }
        }

        public UserManager<User> GetUserManager()
        {
            return userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string userid)
        {
            if (string.IsNullOrEmpty(userid))
            {
                TempData["error"] = "ادخل رقم المستخدم";
                return RedirectToAction(nameof(Index));
            }
            var user = await userManager.FindByIdAsync(userid);
            if (user == null)
            {
                TempData["error"] = "لا يوجد مستخدم بهذا الرقم";
                return RedirectToAction(nameof(Index));
            }
            var vm = new UserVM
            {
                Fullname = user.Fullname,
                Email = user.UserName,

            };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UserVM usersVM)
        {
            try
            {
                //if (!ModelState.IsValid)
                //{
                //   
                //    return View(usersVM);
                //}
                var users = await userManager.FindByIdAsync(usersVM.Id);
                // var users = await userManager.FindByIdAsync(usersVM.Id);
                if (users != null)
                {
                   // users.Id=usersVM.IdUser.ToString();
                    users.Email = usersVM.Email;
                    users.Fullname = usersVM.Fullname;
                    users.UserName = usersVM.Email;
                   // var results = await userManager.CreateAsync(users, usersVM.Password);
                    var result = await userManager.UpdateAsync(users);
                    if (result.Succeeded)
                    {
                        TempData["msg"] = "تم التعديل بنجاح";
                        return RedirectToAction("Index", "Account");
                    }
                    else
                    {
                        TempData["error"] = "خظاء عند التعديل";
                        return View(usersVM);
                    }
                }
                else
                {
                    TempData["error"] = "المستخدم غير موجود";
                    return View(usersVM);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View(usersVM);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Active(string userid)
        {
            if (string.IsNullOrEmpty(userid))
            {
                TempData["error"] = "ادخل رقم المستخدم";
                return RedirectToAction(nameof(Index));
            }
            var user = await userManager.FindByIdAsync(userid);
            if (user == null)
            {
                TempData["error"] = "لا يوجد مستخدم بهذا الرقم";
                return RedirectToAction(nameof(Index));
            }

            user.IsActive = 1;
            await userManager.UpdateAsync(user);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Delete(string userid)

        {
            if (string.IsNullOrEmpty(userid))
            {
                TempData["error"] = "ادخل رقم المستخدم";
                return RedirectToAction(nameof(Index));
            }
            var user = await userManager.FindByIdAsync(userid);
          //var user = await userManager.FindByIdAsync(userid);
            if (user == null)
            {
                TempData["error"] = "لا يوجد مستخدم بهذا الرقم";
                return RedirectToAction(nameof(Index));
            }
            var vm = new UserVM
            {
                Id = user.Id,
                Fullname = user.Fullname,
                Email = user.UserName,

            };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(UserVM usersVM)
        {
            try
            {
                //if (!ModelState.IsValid)
                //{
                //    return View(usersVM);
                //}
                var users = await userManager.FindByIdAsync(usersVM.Id);
                //var users = await userManager.FindByIdAsync(usersVM.IdUser.ToString());
                if (users != null)
                {
                    users.Email = usersVM.Email;
                    users.Fullname = usersVM.Fullname;
                    users.UserName = usersVM.Email;
                    var result = await userManager.DeleteAsync(users);
                    if (result.Succeeded)
                    {
                        TempData["msg"] = "تم الحذف بنجاح";
                        return RedirectToAction("Index", "Account");
                    }
                    else
                    {
                        TempData["error"] = "خظاء عند الحذف";
                        return View(usersVM);
                    }
                }
                else
                {
                    TempData["error"] = "المستخدم غير موجود";
                    return View(usersVM);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View(usersVM);
            }
        }
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
            return RedirectToAction("Login", "Account");
        }
    }

    };
