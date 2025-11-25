using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;

namespace SOOQ2025.Controllers
{
    public class OrdersController : Controller
    {
        private readonly SOOQ2025Context context;

        private readonly IOrdersRepositry repositry;
        private readonly IWebHostEnvironment environment;

        public OrdersController(IOrdersRepositry repositry, SOOQ2025Context context, IWebHostEnvironment environment)
        {
            this.repositry = repositry;
            this.environment = environment;
            this.context = context;
        }

        public ActionResult Index()
        {
            return View(repositry.GetAll());
        }

       // public ActionResult Details(int orderId)
       // {
         //   return View(repositry.GetItems(orderId));
       // }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

       [HttpPost]
        public ActionResult Create(Order order)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    repositry.Add(order);
                    repositry.SaveChange();
                    TempData["msg"] = "تمت الاضافة بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return View(order);
                }
            }
            catch
            {
                return View();
            }
        }

        // GET: OrdersController/Edit/5
        public ActionResult Edit(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم الطلب";
                return RedirectToAction(nameof(Index));
            }
            var order = repositry.GetById(id);
            if (order == null)
            {
                TempData["error"] = "ادخل رقم طلب صحيح";
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        // POST: OrdersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Order order)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var res = repositry.Update(order);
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
                    return View(order);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View(order);
            }
        }

        // GET: OrdersController/Delete/5
        public ActionResult Delete(int id)
        {
            if (id == 0)
            {
                TempData["error"] = "ادخل رقم الطلب";
                return RedirectToAction(nameof(Index));
            }
            var order = repositry.GetById(id);
            if (order == null)
            {
                TempData["error"] = "ادخل رقم طلب صحيح";
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        // POST: OrdersController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Order order)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = repositry.Delete(order);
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
                    return View(order);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View(order);
            }
        }
    }
}
