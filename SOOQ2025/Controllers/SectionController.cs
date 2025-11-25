using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;
using System.Numerics;


namespace SOOQ2025.Controllers
{
    public class SectionController : Controller
    {
        // GET: SectionController
        private readonly SOOQ2025Context context;

        private readonly ISectionRepositry repositry;
        private readonly IWebHostEnvironment environment;

        public SectionController(ISectionRepositry repositry, IWebHostEnvironment environment, SOOQ2025Context context)
        {
            this.repositry = repositry;
            this.environment = environment;
            this.context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var ts = context.Sections.Include(s => s.Sector).ToList();
            return View(ts);
        }  
        // GET: SectionController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: SectionController/Create
        public ActionResult Create()
        {
            var ts = context.Sectors.ToList();
            ViewData["Sectors"] = ts;
            Console.WriteLine(ts);
            return View();
        
        }

        // POST: SectionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Section obj, IFormFile imgFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var finalName = "";
                    if (imgFile != null && imgFile.Length > 0)
                    {
                        var folderName = Path.Combine(environment.WebRootPath, "images");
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
                        obj.SectionImg = finalName;
                    }
                    repositry.Add(obj);
                    repositry.SaveChange();
                    TempData["msg"] = "تمت الاضافة بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return View(obj);
                }
            }
            catch
            {
                return View();
            }
        }

        [HttpGet]
        // GET: SectionController/Edit/5
        public ActionResult Edit(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم المنتج";
                return RedirectToAction(nameof(Index));
            }
            var section = repositry.GetById(id);
            if (section == null)
            {
                TempData["error"] = "ادخل رقم منتج صحيح";
                return RedirectToAction(nameof(Index));
            }
           
                var ts = context.Sectors.ToList();
                ViewData["Sectors"] = ts;

            return View(section);
        }

        // POST: ProductsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Section obj , IFormFile? imgFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var finalName = "";
                    if (imgFile != null && imgFile.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(obj.SectionImg))
                        {
                            if (System.IO.File.Exists(Path.Combine(environment.WebRootPath,obj.SectionImg)))
                            {
                                System.IO.File.Delete(Path.Combine(environment.WebRootPath,obj.SectionImg));
                            }
                        }

                        var folderName = Path.Combine(environment.WebRootPath, "images");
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
                        obj.SectionImg = finalName;
                    }
                    var res = repositry.Update(obj);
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
                    return View(obj);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View(obj);
            }
        }

        // GET: SectionController/Delete/5
        public ActionResult Delete(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم الطبيب";
                return RedirectToAction(nameof(Index));
            }
            var Sec = repositry.GetById(id);
            if (Sec == null)
            {
                TempData["error"] = "ادخل رقم طبيب صحيح";
                return RedirectToAction(nameof(Index));
            }
            return View(Sec);
        }

        // POST: DoctorsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id,Section obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = repositry.Delete(obj);
                    if (result)
                    {
                        repositry.SaveChange();
                        TempData["msg"] = "تم الحذف بنجاح";
                        return RedirectToAction(nameof(Index));
                    }
                    TempData["msg"] = "لم يتم الحذف";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return View(obj);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View(obj);
            }
        }
    }
}
