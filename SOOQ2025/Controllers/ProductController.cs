using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;

namespace SOOQ2025.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepositry repositry;
        private readonly IWebHostEnvironment env;
        private readonly SOOQ2025Context context;
        private object s;

        public ProductController(IProductRepositry repositry, IWebHostEnvironment env,SOOQ2025Context context)
        {
            this.repositry = repositry;
            this.env = env;
            this.context = context;
        }
        // GET: ProductsController
        public ActionResult Index()
        {
            //var products = context.Products
            //    .Include(p => p.Wholesaler) // التأكد من جلب اسم التاجر مع المنتج
            //    .ToList();
            //var e=repositry.GetAll();
            //     return View(e);
           // var ts = context.Products.Include(s => s.Categroy).ToList();
            var ts = context.Products.Include(ss => ss.Wholesaler).ToList();
            return View(ts);

        }

        // GET: ProductsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ProductsController/Create
        public ActionResult Create()
        {
            

            var ts = context.Wholesalers.Include(x => x.User ).ToList();
            ViewData["Wholesalers"] = ts;
            var tss = context.Categoriess.ToList();
            ViewData["Categoriess"] = tss;
         
           


            return View();

        }
        //var ts = context.Wholesalers.ToList();




        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product obj, IFormFile imgFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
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
                        obj.prodImage = finalName;
                    }
                    repositry.Add(obj);
                    repositry.SaveChange();
                    TempData["msg"] = "تمت الاضافة بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                else
                {

                    var ts = context.Wholesalers.Include(x => x.User).ToList();
                    ViewData["Wholesalers"] = ts;
                    var tss = context.Categoriess.ToList();
                    ViewData["Categoriess"] = tss;
                    return View(obj);
                }
            }
            catch
            {
                var ts = context.Wholesalers.Include(x => x.User).ToList();
                ViewData["Wholesalers"] = ts;
                var tss = context.Categoriess.ToList();
                ViewData["Categoriess"] = tss;
                return View();
            }
        }

        // GET: ProductsController/Edit/5
        public ActionResult Edit(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم المنتج";
                return RedirectToAction(nameof(Index));
            }
            var product = repositry.GetById(id);
            if (product == null)
            {
                TempData["error"] = "ادخل رقم منتج صحيح";
                return RedirectToAction(nameof(Index));
            }
            var ts = context.Wholesalers.Include(x => x.User).ToList();
            ViewData["Wholesalers"] = ts;
            return View(product);
        }

        // POST: ProductsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product obj, IFormFile? imgFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var finalName = "";
                    if (imgFile != null && imgFile.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(obj.prodImage))
                        {
                            if (System.IO.File.Exists(Path.Combine(env.WebRootPath, obj.prodImage)))
                            {
                                System.IO.File.Delete(Path.Combine(env.WebRootPath, obj.prodImage));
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
                       obj.prodImage = finalName;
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

       // GET: ProductsController/Delete/5
        public ActionResult Delete(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم المنتج";
                return RedirectToAction(nameof(Index));
            }
            var product = repositry.GetById(id);
            if (product == null)
            {
                TempData["error"] = "ادخل رقم منتج صحيح";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // POST: ProductsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Product obj)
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
                    return View();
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
