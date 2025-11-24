using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Family_Tree.Data;
using Famıly_Tree.Models;
using System.Linq;

namespace Famıly_Tree.Controllers
{
    public class AboutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AboutController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ عرض صفحة من نحن
        public IActionResult Index()
        {
            var content = _context.AboutContents.FirstOrDefault();
            return View(content);
        }

        // ✅ عرض صفحة التعديل - Admin فقط
       // [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Edit()
        {
            var content = _context.AboutContents.FirstOrDefault();
            return View(content);
        }

        // ✅ حفظ التعديلات مع Redirect
       // [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Edit(AboutContent model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var content = _context.AboutContents.FirstOrDefault();

            if (content == null)
            {
                _context.AboutContents.Add(model);
            }
            else
            {
                content.Title = model.Title;
                content.Description = model.Description;
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
