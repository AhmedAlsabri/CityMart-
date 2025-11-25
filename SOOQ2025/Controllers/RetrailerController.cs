using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;
using SOOQ2025.ViewModel;

namespace SOOQ2025.Controllers
{
    public class RetrailerController : Controller
    {

        private readonly UserManager<User> userManager;
        private readonly IRetrailRepositry repositry;
        private readonly IWebHostEnvironment env;

        public RetrailerController(UserManager<User> userManager, IRetrailRepositry repositry, IWebHostEnvironment env)
        {
            this.userManager = userManager;
            this.repositry = repositry;
            this.env = env;
        }

        // GET: DoctorsController
        public async Task<ActionResult> Index()
        {
            var RetrailerVmList = new List<RetrailerVM>();
            var retrail = repositry.GetAll();

            foreach (var Retrailer in retrail)
            {
                var RetVm = new RetrailerVM
                { 
                    
                    Phone = Retrailer.Phone,
                   
                    Nametrading = Retrailer.Nametrading,
                    infocard = Retrailer.infocard,
                    Contracttrading = Retrailer.Contracttrading,
                    IdRetrail = Retrailer.IdRetrail,

                };
                var user = await userManager.FindByIdAsync(Retrailer.UserId);
                if (user != null)
                {
                    RetVm.FullName = user.Fullname;
                    RetVm.Email = user.Email;

                }
                RetrailerVmList.Add(RetVm);

            }
            return View(RetrailerVmList);
        }




        // GET: DoctorsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        //GET: DoctorsController/Create
       [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // POST: DoctorsController/Create
        [HttpPost]
        public async Task<ActionResult> Create(RetrailerVM obj, IFormFile imgFile, IFormFile imgFile2)
        {
            try
            {
               
                   
                    var checkaUserEmail = await userManager.FindByEmailAsync(obj.Email);
                    if (checkaUserEmail != null)
                    {
                        ModelState.AddModelError("Email", "الايميل موجود مسبقا قم بادخال ايميل اخر");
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
                        obj.Contracttrading = finalName;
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
                    obj.infocard = finalName2;
                }

                var users = new User
                    {
                        Fullname = obj.FullName,
                        Email = obj.Email,
                        UserName = obj.Email,
                    };
                    var result = await userManager.CreateAsync(users, obj.Password);
                    if (result.Succeeded)
                    {
                        var user = await userManager.FindByNameAsync(obj.Email);
                        if (user != null)
                        {
                            var nwReteail = new Retrailer
                            {
                                UserId = user.Id,
                                Address = obj.Address,
                                Phone = obj.Phone,
                                Nametrading = obj.Nametrading,
                                infocard = obj.infocard,
                                Contracttrading = obj.Contracttrading,

                            };
                            repositry.Add(nwReteail);
                            repositry.SaveChange();
                            TempData["msg"] = "تمت الاضافة بنجاح";
                            return RedirectToAction(nameof(Index));
                        }
                        else
                        {

                            ModelState.AddModelError(string.Empty, "لم يتم انشاء التاجر");
                            return View(obj);
                        }
                    }
                    else
                    {
                        return RedirectToAction(nameof(Index));

                    }
                    // ModelState.AddModelError(string.Empty, "خظاء عند الانشاء");
                
                
                return View(obj);


            }
            catch
            {
                return View(obj);
            }
        }

        //// GET: DoctorsController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم التاجر";
                return RedirectToAction(nameof(Index));
            }
            var retrailer = repositry.GetById(id);
            if (retrailer != null)
            {
                var user = await userManager.FindByIdAsync(retrailer.UserId);
                if (user != null)
                {
                    var REVm = new RetrailerVM
                    {
                        IdRetrail = retrailer.IdRetrail,

                        FullName = user.Fullname,
                        Phone = retrailer.Phone,
                        Email = user.Email,

                        Address = retrailer.Address,
                    Nametrading = retrailer.Nametrading,
                    infocard = retrailer.infocard,
                    Contracttrading = retrailer.Contracttrading,
                    UserId = user.Id,
                    };
                    return View(REVm);
                }
            }
            TempData["error"] = "ادخل رقم  صحيح";
            return RedirectToAction(nameof(Index));

        }

        // POST: DoctorsController/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit( RetrailerVM obj, IFormFile? imgFile, IFormFile? imgFile2)
        {
            try
            {
         
                // تحديث بيانات المستخدم
             
                // تحديث بيانات التاجر
                var existingRetrailer = repositry.GetById(obj.IdRetrail); // احصل على التاجر الحالي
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
                    obj.Contracttrading = finalName;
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
                    obj.infocard = finalName2;
                }

                existingRetrailer.Address = obj.Address;
                existingRetrailer.Phone = obj.Phone;
                existingRetrailer.Nametrading = obj.Nametrading;
                existingRetrailer.infocard = obj.infocard;
                existingRetrailer.Contracttrading = obj.Contracttrading;

                //// معالجة تحميل الملفات إذا تم رفعها
                //if (obj.infocard != null)
                //{
                //    existingRetrailer.infocard = await SaveFile(obj.infocard);
                //}
                //if (obj.Contracttrading != null)
                //{
                //    existingRetrailer.Contracttrading = await SaveFile(obj.Contracttrading);
                //}

                repositry.Update(existingRetrailer);
                var user = await userManager.FindByIdAsync(obj.UserId); // احصل على المستخدم الحالي
                if (user == null)
                {
                    TempData["error"] = "المستخدم غير موجود";
                    return View(obj);
                }

                user.Fullname = obj.FullName;
                var result = await userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    TempData["error"] = "فشل في تحديث بيانات المستخدم";
                    return View(obj);
                }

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

        // GET: DoctorsController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم صحيح";
                return RedirectToAction(nameof(Index));
            }
            var retrailer = repositry.GetById(id);
            if (retrailer != null)
            {
                var user = await userManager.FindByIdAsync(retrailer.UserId);
                if (user != null)
                {
                    var REVm = new RetrailerVM
                    {
                        IdRetrail = retrailer.IdRetrail,

                        FullName = user.Fullname,
                        Phone = retrailer.Phone,
                        Email = user.Email,

                        Address = retrailer.Address,
                        Nametrading = retrailer.Nametrading,
                        infocard = retrailer.infocard,
                        Contracttrading = retrailer.Contracttrading,
                        UserId = user.Id,
                    };
                    return View(REVm);
                }
            }
            TempData["error"] = "ادخل رقم  صحيح";
            return RedirectToAction(nameof(Index));

        }

        // POST: DoctorsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, RetrailerVM obj)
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
                user.Fullname = obj.FullName;
                var result = await userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    TempData["error"] = "لم يتم الحذف";
                    return RedirectToAction(nameof(Index));
                }

                // تحديث بيانات التاجر
                var existingRetrailer = repositry.GetById(obj.IdRetrail); // احصل على التاجر الحالي
                if (existingRetrailer == null)
                {
                    TempData["error"] = "التاجر غير موجود";
                    return View(obj);
                }

                existingRetrailer.Address = obj.Address;
                existingRetrailer.Phone = obj.Phone;
                existingRetrailer.Nametrading = obj.Nametrading;
                existingRetrailer.infocard = obj.infocard;
                existingRetrailer.Contracttrading = obj.Contracttrading;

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

        [HttpGet]
        public async Task<IActionResult> Active(string UserId)
        {
            if (string.IsNullOrEmpty(UserId))
            {
                TempData["error"] = "ادخل رقم المستخدم";
                return RedirectToAction(nameof(Index));
            }
            var user = await userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                TempData["error"] = "لا يوجد مستخدم بهذا الرقم";
                return RedirectToAction(nameof(Index));
            }

            user.IsActive = 1;
            await userManager.UpdateAsync(user);
            return RedirectToAction(nameof(Index));
        }





    }
}
