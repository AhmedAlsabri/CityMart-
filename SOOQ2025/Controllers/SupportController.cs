using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.Date;
using SOOQ2025.Models;
namespace SOOQ2025.Controllers
{
    public class SupportController : Controller
    {
        private readonly SOOQ2025Context _context;

        public SupportController(SOOQ2025Context context)
        {
            _context = context;
        }

        // عرض جميع الرسائل
        public async Task<IActionResult> Index()
        {
            var messages = await _context.Supports.ToListAsync();
            return View(messages);
        }

        // عرض صفحة إنشاء رسالة جديدة
        public IActionResult response()
        {
            return View();
        }

        // إنشاء رسالة جديدة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> response(Support support)
        {
            if (ModelState.IsValid)
            {
                support.Date = DateTime.UtcNow;
                _context.Supports.Add(support);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(support);
        }

        // عرض صفحة تعديل رسالة
        //public async Task<IActionResult> Edit(int id)
        //{
        //    var message = await _context.Supports.FindAsync(id);
        //    if (message == null)
        //        return NotFound();

        //    return View(message);
        //}

        // تعديل رسالة
        [HttpPost]
        [ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, Support support)
        //{
        //    if (id != support.id)
        //        return NotFound();

        //    if (ModelState.IsValid)
        //    {
        //        _context.Update(support);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(support);
        //}

        // حذف رسالة
        public async Task<IActionResult> Delete(int id)
        {
            var message = await _context.Supports.FindAsync(id);
            if (message == null)
                return NotFound();

            return View(message);
        }

        // تأكيد حذف الرسالة
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var message = await _context.Supports.FindAsync(id);
            if (message != null)
            {
                _context.Supports.Remove(message);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
