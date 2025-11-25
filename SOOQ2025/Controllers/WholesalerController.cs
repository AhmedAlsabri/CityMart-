using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;
using SOOQ2025.ViewModel;

namespace SOOQ2025.Controllers
{
    public class WholesalerController : Controller
    {

        private readonly UserManager<User> userManager;
        private readonly IWholesalerRepositry repositry;
        private readonly IWebHostEnvironment env;
        private readonly SOOQ2025Context context;

        public WholesalerController(UserManager<User> userManager, IWholesalerRepositry repositry, IWebHostEnvironment env, SOOQ2025Context context)
        {
            this.userManager = userManager;
            this.repositry = repositry;
            this.env = env;
            this.context = context;
        }
        public async Task<ActionResult> Index()
        {
            var WholesalerVmList = new List<WholesalerVM>();
            var Wholesale = repositry.GetAll();

            //var ts = context.Wholesalers.Include(s => s.Sector).ToList();
            //return View(ts);
            foreach (var Wholesaler in Wholesale)
            {
                var WholesalerVm = new WholesalerVM
                {
                     IdWho = Wholesaler.IdWho,
                    //Fullname = user.Fullname,
                    Phone = Wholesaler.Phone,
                    Address = Wholesaler.Address,
                    Nametrading = Wholesaler.Nametrading,
                    logo = Wholesaler.logo,
                    recordImg = Wholesaler.recordImg,
                    // IsActive = Wholesale.IsActive,
                };

                
                var user = await userManager.FindByIdAsync(Wholesaler.UserId.ToString());
                if (user != null)
                {
                    WholesalerVm.Fullname = user.Fullname;
                    WholesalerVm.Email = user.Email;

                   // WholesalerVm.UserId = user.Id;



                }
                WholesalerVmList.Add(WholesalerVm);
            }
            return View(WholesalerVmList);
        }

        public ActionResult Details(int id)
        {
            return View();
        }


        


       // GET: DoctorsController/Create
        [HttpGet]
        public ActionResult Create()
        {

            var ts = context.Sectors.ToList();
            ViewData["Sectors"] = ts;

            return View();
            //    var Sector = context.Sectors
            //                    .Select(w => new SelectListItem
            //                    {
            //                        Value = w.IdSector.ToString(),
            //                        Text = w.Name
            //                    }).ToList();

            //var viewModel = new WholesalerVM
            //{
            //    Sectors = Sector
            //    };

            //    return View(viewModel);


        }

        public async Task<ActionResult> Create(WholesalerVM obj, IFormFile? imgFile, IFormFile? imgFile2)
        {

            try
            {
                var ts = context.Sectors.ToList();
                var checkaUserEmail = await userManager.FindByEmailAsync(obj.Email);
                if (checkaUserEmail != null)
                {
                    ModelState.AddModelError("Email", "الايميل موجود مسبقا قم بادخال ايميل اخر");
                    ViewData["Sectors"] = ts;
                    return View(obj);
                }
                //if (!ModelState.IsValid)
                // {

                //  ViewData["Sectors"] = ts;
                //  return View(obj);
                // }
                var finalName = "";
                if (imgFile != null && imgFile.Length > 0)
                {
                    var folderName = Path.Combine(env.WebRootPath, "images");
                    if (!Directory.Exists(folderName))
                    {
                        Directory.CreateDirectory(folderName);
                    }
                    var ext = Path.GetExtension(imgFile.FileName);
                    var uqName = DateTime.Now.ToString("yyyyMMddhhmmssfff");

                    var imgName = Path.Combine(folderName, $"{uqName}.{ext}");

                    using (FileStream str = new FileStream(imgName, FileMode.Create))
                    {
                        imgFile.CopyTo(str);
                    }
                    finalName = Path.Combine("images", $"{uqName}.{ext}");

                }
                if (!string.IsNullOrEmpty(finalName))
                {
                    obj.logo = finalName;
                }

                var finalName2 = "";
                if (imgFile2 != null && imgFile2.Length > 0)
                {
                    var folderName = Path.Combine(env.WebRootPath, "images");
                    if (!Directory.Exists(folderName))
                    {
                        Directory.CreateDirectory(folderName);
                    }
                    var ext = Path.GetExtension(imgFile2.FileName);
                    var uqName = DateTime.Now.ToString("yyyyMMddhhmmssfff");

                    var imgName = Path.Combine(folderName, $"{uqName}.{ext}");

                    using (FileStream str = new FileStream(imgName, FileMode.Create))
                    {
                        imgFile2.CopyTo(str);
                    }
                    finalName2 = Path.Combine("images", $"{uqName}.{ext}");

                }
                if (!string.IsNullOrEmpty(finalName2))
                {
                    obj.recordImg = finalName2;
                }


                var users = new User
                {
                    Fullname = obj.Fullname,
                    Email = obj.Email,
                    UserName = obj.Email,
                    
                    //repositry.Add(users);
                };
                var result = await userManager.CreateAsync(users, obj.Password);
                if (result.Succeeded)
                {
                    var user = await userManager.FindByNameAsync(obj.Email);
                    if (user != null)
                    {
                        if(obj.IdSector ==0)
                        {
                            TempData["msg"] = "يجب اتيار القطاع";
                          
                            ViewData["Sectors"] = ts;
                            return View(obj);
                        }
                        var nwWho = new Wholesaler
                        {
                            Address = obj.Address,
                            Phone = obj.Phone,
                            Nametrading = obj.Nametrading,
                            logo = obj.logo,
                            recordImg = obj.recordImg,
                            IdSector = obj.IdSector,
                            UserId = users.Id,
                        };
                        repositry.Add(nwWho);
                        repositry.SaveChange();
                        TempData["msg"] = "تمت الاضافة بنجاح";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "لم يتم انشاء التاجر");
                        
                        ViewData["Sectors"] = ts;
                        return View(obj);
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "خظاء عند الانشاء");
                    ViewData["Sectors"] = ts;
                    return View(obj);
                }




                //var ts = context.Sectors.ToList();
                //ViewData["Sectors"] = ts;
                ViewData["Sectors"] = ts;
                return View(obj);
            

                }
            catch
            {
                var ts = context.Sectors.ToList();
                ViewData["Sectors"] = ts;
                return View();
            }
        }

        // GET: DoctorsController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم ";
                return RedirectToAction(nameof(Index));
            }
            var wholesal = repositry.GetById(id);
            if (wholesal != null)
            {
                var user = await userManager.FindByIdAsync(wholesal.UserId);
                if (user != null)
                {
                    var docVm = new WholesalerVM
                    {
                        Fullname = user.Fullname,
                        Phone = wholesal.Phone,
                       Address = wholesal.Address,
                        Email = user.Email,
                        Nametrading = wholesal.Nametrading,
                        logo = wholesal.logo,
                        recordImg = wholesal.recordImg,
                        UserId = user.Id,
                        IdWho = wholesal.IdWho,

                    };
                    return View(docVm);
                }
            }
            TempData["error"] = "ادخل رقم  صحيح";
            return RedirectToAction(nameof(Index));

        }

        // POST: DoctorsController/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(WholesalerVM obj ,IFormFile? imgFile, IFormFile? imgFile2)
        {
            try
            {
               

                // تحديث بيانات التاجر
                var existingRetrailer = repositry.GetById(obj.IdWho); // احصل على التاجر الحالي
                if (existingRetrailer == null)
                {
                    TempData["error"] = "التاجر غير موجود";
                    return View(obj);
                }

                var finalName = "";
                if (imgFile != null && imgFile.Length > 0)
                {
                    var folderName = Path.Combine(env.WebRootPath, "images");
                    if (!Directory.Exists(folderName))
                    {
                        Directory.CreateDirectory(folderName);
                    }
                    var ext = Path.GetExtension(imgFile.FileName);
                    var uqName = DateTime.Now.ToString("yyyyMMddhhmmssfff");

                    var imgName = Path.Combine(folderName, $"{uqName}.{ext}");

                    using (FileStream str = new FileStream(imgName, FileMode.Create))
                    {
                        imgFile.CopyTo(str);
                    }
                    finalName = Path.Combine("images", $"{uqName}.{ext}");

                }
                if (!string.IsNullOrEmpty(finalName))
                {
                    obj.logo = finalName;
                }

                var finalName2 = "";
                if (imgFile2 != null && imgFile2.Length > 0)
                {
                    var folderName = Path.Combine(env.WebRootPath, "images");
                    if (!Directory.Exists(folderName))
                    {
                        Directory.CreateDirectory(folderName);
                    }
                    var ext = Path.GetExtension(imgFile2.FileName);
                    var uqName = DateTime.Now.ToString("yyyyMMddhhmmssfff");

                    var imgName = Path.Combine(folderName, $"{uqName}.{ext}");

                    using (FileStream str = new FileStream(imgName, FileMode.Create))
                    {
                        imgFile2.CopyTo(str);
                    }
                    finalName2 = Path.Combine("images", $"{uqName}.{ext}");

                }
                if (!string.IsNullOrEmpty(finalName2))
                {
                    obj.recordImg = finalName2;
                }



                existingRetrailer.Address = obj.Address;
                existingRetrailer.Phone = obj.Phone;
                existingRetrailer.Nametrading = obj.Nametrading;
                existingRetrailer.logo = obj.logo;
                existingRetrailer.recordImg = obj.recordImg;
               

                var user = await userManager.FindByIdAsync(obj.UserId); // احصل على المستخدم الحالي
                if (user == null)
                {
                    TempData["error"] = "المستخدم غير موجود";
                    return View(obj);
                }

                user.Fullname = obj.Fullname;
                var result = await userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    TempData["error"] = "فشل في تحديث بيانات المستخدم";
                    return View(obj);
                }
                repositry.Update(existingRetrailer);
                repositry.SaveChange();

                TempData["msg"] = "تم التعديل بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View(obj);
            }
          
        }

        /// <summary>
        //GET: /Delete/5
        /// </summary>
        /// <param name = "id" ></ param >
        /// < param name="obj"></param>
        /// <returns></returns>
        public async Task<ActionResult> Delete(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم صحيح";
                return RedirectToAction(nameof(Index));
            }
            var wholesaler = repositry.GetById(id);
            if (wholesaler != null)
            {
                var user = await userManager.FindByIdAsync(wholesaler.UserId);
                if (user != null)
                {
                    var REVm = new WholesalerVM
                    {
                        IdWho = wholesaler.IdWho,

                        Fullname = user.Fullname,
                        Phone = wholesaler.Phone,
                        Email = user.Email,

                        Address = wholesaler.Address,
                        Nametrading = wholesaler.Nametrading,
                        logo = wholesaler.logo,
                        recordImg = wholesaler.recordImg,
                        UserId = user.Id,
                    };
                    return View(REVm);
                }
            }
            TempData["error"] = "ادخل رقم  صحيح";
            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, WholesalerVM obj)
        {
            try
            {
                var user = await userManager.FindByIdAsync(obj.UserId); // احصل على المستخدم الحالي
                if (user == null)
                {
                    TempData["error"] = "المستخدم غير موجود";
                    return View(obj);
                }
                user.Email = obj.Email;
                user.Fullname = obj.Fullname;
                var result = await userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    TempData["error"] = "لم يتم الحذف";
                    return RedirectToAction(nameof(Index));
                }

                // تحديث بيانات التاجر
                var existingRetrailer = repositry.GetById(obj.IdWho); // احصل على التاجر الحالي
                if (existingRetrailer == null)
                {
                    TempData["error"] = "التاجر غير موجود";
                    return View(obj);
                }

                existingRetrailer.Address = obj.Address;
                existingRetrailer.Phone = obj.Phone;
                existingRetrailer.Nametrading = obj.Nametrading;
                existingRetrailer.logo = obj.logo;
                existingRetrailer.recordImg = obj.recordImg;

                repositry.Delete(existingRetrailer);

                repositry.SaveChange();
                TempData["msg"] = "تم الحذف بنجاح";
                return RedirectToAction(nameof(Index));




            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;

                return View(obj);
            }
        }
    }
}
