using Microsoft.AspNetCore.Mvc;
using SOOQ2025.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.Date;
using SOOQ2025.Models;
using System;

namespace SOOQ2025.Controllers
{
    public class CategoriesController : Controller
    {
    
        private readonly ICategoriesRepositry repositry;
        private readonly IWebHostEnvironment env;
        private readonly SOOQ2025Context context;
        public CategoriesController(ICategoriesRepositry repositry, IWebHostEnvironment env, SOOQ2025Context context)
        {
            this.context= context;
            this.repositry = repositry;
            this.env = env;
        }
        // GET: CategoriesController
        public ActionResult Index()
        {
            var ts = context.Categoriess.Include(s => s.Section).ToList();
            return View(ts);
        }

        // GET: CategoriesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CategoriesController/Create
        public ActionResult Create()
        {
            var ts = context.Sections.ToList();

            ViewData["Sections"] = ts;

            return View();
        }
       

        // POST: CategoriesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Categories category, IFormFile imgFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    /*//ADD TO DB
                    context.Students.Add(obj);
                    //save change
                    context.SaveChanges();*/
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
                        category.catImage = finalName;
                    }
                    repositry.Add(category);
                  repositry.SaveChange();
                    TempData["msg"] = "تمت الاضافة بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    var ts = context.Sections.ToList();
                    ViewData["Sections"] = ts;

                    return View(category);
                }
            }
            catch
            {
                var ts = context.Sections.ToList();
                ViewData["Sections"] = ts;

                return View();
            }
        }

        //// GET: CategoriesController/Edit/5
        public ActionResult Edit(int id)
        {
            if (id == 0)

            {
                TempData["error"] = "ادخل رقم القسم";
                return RedirectToAction(nameof(Index));
            }
            var category = repositry.GetById(id);
            if (category == null)
            {
                TempData["error"] = "ادخل رقم صنف صحيح";
                return RedirectToAction(nameof(Index));
            }
            var ts = context.Sections.ToList();

            ViewData["Sections"] = ts;
            return View(category);
        }

        // POST: CategoriesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Categories category, IFormFile? imgFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var finalName = "";
                    if (imgFile != null && imgFile.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(category.catImage))
                        {
                            if (System.IO.File.Exists(Path.Combine(env.WebRootPath, category.catImage)))
                            {
                                System.IO.File.Delete(Path.Combine(env.WebRootPath, category.catImage));
                            }
                        }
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
                        category.catImage = finalName;
                    }
                    var res = repositry.Update(category);
                    if (res != null)
                    {
                        repositry.SaveChange();
                        TempData["msg"] = "تم التعديل بنجاح";
                        return RedirectToAction(nameof(Index));
                    }
                    TempData["msg"] = "لم يتم التعديل";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    var ts = context.Sections.ToList();

                    ViewData["Sections"] = ts;
                    return View(category);
                }
            }
            catch (Exception ex)
            {
                var ts = context.Sections.ToList();

                ViewData["Sections"] = ts;
                TempData["error"] = ex.Message;
                return View(category);
            }
        }

        // GET: CategoriesController/Delete/5
        public ActionResult Delete(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم القسم";
                return RedirectToAction(nameof(Index));
            }
            var category = repositry.GetById(id);
            if (category == null)
            {
                TempData["error"] = "ادخل رقم صنف صحيح";
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // POST: CategoriesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Categories category)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var result = repositry.Delete(category);
                    if (result)
                    {
                        repositry.SaveChange();
                        TempData["msg"] = "تم الحذف بنجاح";
                        return RedirectToAction(nameof(Index));
                    }
                    TempData["msg"] = "لا يمكنك الحذف";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return View(category);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View(category);
            }
        }
    }
}
