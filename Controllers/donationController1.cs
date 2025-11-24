using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Family_Tree.Data;
using Famıly_Tree.Models;
using System.Linq;

namespace Famıly_Tree.Controllers
{
    public class DonationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DonationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ عرض صفحة التبرعات




        public IActionResult Index()
        {
            // تأكد أولاً أن المستخدم مسجّل دخول
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            // جلب بيانات المستخدم من قاعدة البيانات
            var user = _context.Users
                .FirstOrDefault(u => u.UserName == User.Identity.Name);

            // تحقق الصلاحية المؤمّنة
            if (user == null || (!user.CanAccessDonationPage && !User.IsInRole("Admin")))
            {
                // توجيه عادي دون ظهور AccessDenied
                return RedirectToAction("Index", "Family");
            }

            // لو كل شيء صحيح، اعرض المحتوى
            var donation = _context.DonationContents.FirstOrDefault();
            if (donation == null)
                donation = new DonationContent();

            return View(donation);
        }



        // ✅ عرض صفحة التعديل - Admin فقط
        // [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Edit()
        {
            var content = _context.DonationContents.FirstOrDefault();
            return View(content);
        }

        // ✅ حفظ التعديلات - Admin فقط
        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Edit(DonationContent model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var content = _context.DonationContents.FirstOrDefault();

            if (content == null)
            {
                // لو مفيش بيانات — نضيفها
                _context.DonationContents.Add(model);
            }
            else
            {
                // تعديل البيانات
                content.Title = model.Title;
                content.Description = model.Description;
                content.VodafoneNumber = model.VodafoneNumber;
                content.BankAccount = model.BankAccount;
            }

            _context.SaveChanges();

            // ✅ بعد الحفظ نعمل redirect لصفحة التبرعات
            return RedirectToAction("Index");
        }
      //  [Authorize(Roles = "Admin")]
        public IActionResult ManageDonationPermission()
        {
            var users = _context.Users.ToList(); // جلب جميع المستخدمين
            return View(users); // عرضهم في الـ View
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult ToggleDonationAccess(string userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                user.CanAccessDonationPage = !user.CanAccessDonationPage;
                _context.SaveChanges();

                TempData["Success"] = user.CanAccessDonationPage
                    ? $"تم منح صلاحية التبرع للمستخدم {user.UserName}"
                    : $"تم إلغاء صلاحية التبرع للمستخدم {user.UserName}";
            }
            else
            {
                TempData["Error"] = "المستخدم غير موجود.";
            }

            return RedirectToAction("ManageDonationPermission");
        }

    }
}
