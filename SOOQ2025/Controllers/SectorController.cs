using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;

namespace SOOQ2025.Controllers
{
    public class SectorController : Controller
    {
        private readonly ISectorRepositry repositry;
        private readonly IWebHostEnvironment environment;

        public SectorController(ISectorRepositry repositry, IWebHostEnvironment environment)
        {
            this.repositry = repositry;
            this.environment = environment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(repositry.GetAll());
        }


        // GET: SectorController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: SectorController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SectorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Sector obj, IFormFile imgFile)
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
                        obj.Img = finalName;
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
        // GET: SectorController/Edit/5
        public ActionResult Edit(int id)
        {
            if (id == 0)

            {
                TempData["error"] = "ادخل رقم القسم";
                return RedirectToAction(nameof(Index));
            }
            var sectors = repositry.GetById(id);
            if (sectors == null)
            {
                TempData["error"] = "ادخل رقم صنف صحيح";
                return RedirectToAction(nameof(Index));
            }
            return View(sectors);
        }

        // POST: CategoriesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Sector obj, IFormFile? imgFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var finalName = "";
                    if (imgFile != null && imgFile.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(obj.Img))
                        {
                            if (System.IO.File.Exists(Path.Combine(environment.WebRootPath, obj.Img)))
                            {
                                System.IO.File.Delete(Path.Combine(environment.WebRootPath, obj.Img));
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
                        obj.Img = finalName;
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

        [HttpGet]
        //// GET: CategoriesController/Delete/5
        public ActionResult Delete(int id)
        {
            if (id == 0)

            {
                TempData["error"] = "ادخل رقم القطاع";
                return RedirectToAction(nameof(Index));
            }
            var sectors = repositry.GetById(id);
            if (sectors == null)
            {
                TempData["error"] = "ادخل رقم قطاع صحيح";
                return RedirectToAction(nameof(Index));
            }
            return View(sectors);
        }

        // POST: CategoriesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Sector obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var res = repositry.Delete(obj);
                    if (res)
                    {
                        repositry.SaveChange();
                        TempData["msg"] = "تم الحذف بنجاح";
                        return RedirectToAction(nameof(Index));
                    }
                    TempData["error"] = "لم يتم الحذف ";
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
                return RedirectToAction(nameof(Index));
            }

        }
    }
}
