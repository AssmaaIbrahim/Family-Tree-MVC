using Family_Tree.Data;
using Famıly_Tree.Models;
using Famıly_Tree.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Famıly_Tree.Controllers
{
    public class FamilyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public FamilyController(IWebHostEnvironment _env , ApplicationDbContext context)
        {
            _context = context;
            this._env = _env;
        }

    
        public IActionResult Index()
        {
            // هات كل البيانات من الجدول
            var members = _context.FamilyMembers
     .Select(m => new UpdateMemberViewModel
     {
         Id = m.Id,
         Name = m.Name,
         ParentId = m.ParentId,
         BirthYear = m.BirthYear,
         DeathYear = m.DeathYear,
         IsDead = m.IsDead,
         Gender = m.gender,
         ImageUrl = m.ImageUrl,
         NationalIdCard = m.nationalIdCard,
         Phone = m.phone,
         IsVIP = m.IsVIP
     })
     .ToList();

            return View(members); // or a ViewModel if you prefer
     
        
        }

        #region Add
        [Authorize]
        [HttpGet]
        public IActionResult AddPerson(int id)
        {
            // هات كل البيانات من الجدول
            var members = _context.FamilyMembers.ToList();
          
            ViewBag.ParentId = id; // for select dropdown
            
            return View(); // or a ViewModel if you prefer
        }


       
        [HttpPost]
        public async Task<IActionResult> SavePerson(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ParentId = model.ParentId;
                return View("AddPerson", model);
            } 

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // Example: move data to Pending table
            var pendingPerson = new PendingFamilyMember
            {
                Name = model.Name,
                BirthYear = model.BirthYear,
                DeathYear = model.DeathYear,
                IsDead = model.IsDead,
                Phone = model.Phone,
                Gender = model.Gender,
                ParentId = model.ParentId,
                NationalIdCard = model.NationalIdCard,
                UserId = userId
               
            };
            if (model.ImageFile != null)
            {
                try
                {
                    pendingPerson.ImageUrl = SaveImage(model.ImageFile);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("ImageFile", ex.Message);
                    ViewBag.ParentId = model.ParentId;
                    return View("AddPerson", model);
                }
            }
            else
            {
                pendingPerson.ImageUrl = "/images/default.png";
            }

            await _context.PendingFamilyMembers.AddAsync(pendingPerson);
            await _context.SaveChangesAsync();

            TempData["Success"] ="تم إرسال الطلب للمراجعة.";
            return RedirectToAction("Index");

        }
        #endregion

        #region Edit
        [Authorize]
        [HttpGet]
        public IActionResult EditMember(int id)
        {
            var member = _context.FamilyMembers.FirstOrDefault(m => m.Id == id);
            var model = new UpdateMemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                BirthYear = member.BirthYear,
                DeathYear = member.DeathYear,
                IsDead = member.IsDead,
                ParentId = member.ParentId,
                NationalIdCard = member.nationalIdCard,
                Phone = member.phone,
                Gender = member.gender
            };

            return View(model);
        }


        [HttpPost]
        public IActionResult UpdateNode(UpdateMemberViewModel member,IFormFile ImageFile)
        {
   
            var existing = _context.FamilyMembers.FirstOrDefault(c => c.Id == member.Id);
            if (existing == null)
                return View("EditMember", member);
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var pinding = new PendingFamilyMember
            {
                OriginalId = member.Id, // حفظ ID الأصلي لتحديثه لاحقًا
                Name = member.Name,
                BirthYear = member.BirthYear,
                DeathYear = member.DeathYear,
                IsDead = member.IsDead,
                ParentId = member.ParentId,
                NationalIdCard = member.NationalIdCard,
                Phone = member.Phone,
                Gender=member.Gender,
                UserId = userId,
                ImageUrl=member.ImageUrl
            };
            if (ImageFile != null)
            {
                try
                {
                    pinding.ImageUrl = SaveImage(ImageFile);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("ImageFile", ex.Message);
                    return View("EditMember", member);
                }
            }
            else
            {
                pinding.ImageUrl = existing.ImageUrl; // الاحتفاظ بالصورة القديمة إذا لم يتم تحميل صورة جديدة
            }
            _context.PendingFamilyMembers.Add(pinding);

            _context.SaveChanges();
            TempData["Success"] ="تم إرسال التحديث للمراجعة.";
            return RedirectToAction("Index");
        }
        #endregion

        #region Delete
      

        [Authorize]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!User.IsInRole("Admin"))
            {
                TempData["Error"] = "🚫 لا تملك صلاحية لحذف هذا الفرد.";
                return RedirectToAction("Index", "Family");
            }

            var member = _context.FamilyMembers
                .Include(m => m.Children)
                .FirstOrDefault(m => m.Id == id);


            if (member == null)
            {
                TempData["Error"] = "الفرد غير موجود.";
                return RedirectToAction("Index", "Family");
            }

            if (member.Children.Any())
            {
                TempData["Error"] = "لا يمكن حذف الفرد لأنه لديه أبناء.";
                return RedirectToAction("Index", "Family");
            }

            _context.FamilyMembers.Remove(member);
            _context.SaveChanges();

            TempData["Success"] = "تم الحذف بنجاح.";
            return RedirectToAction("Index", "Family");
        }
        #endregion
        [Authorize]
        [HttpPost]
        public IActionResult MakeVIP(int id)
        {
            if (!User.IsInRole("Admin"))
            {
                TempData["Error"] = "🚫 لا تملك صلاحية لتعيين VIP.";
                return RedirectToAction("Index", "Family");
            }

            var member = _context.FamilyMembers.FirstOrDefault(m => m.Id == id);
            if (member == null)
            {
                TempData["Error"] = "الفرد غير موجود.";
                return RedirectToAction("Index", "Family");
            }

            if (member.IsDead)
            {
                TempData["Error"] = "لا يمكن تعيين VIP لشخص متوفي.";
                return RedirectToAction("Index", "Family");
            }

            member.IsVIP = !member.IsVIP;
            _context.SaveChanges();

            TempData["Success"] = (bool)member.IsVIP
                ? "تم تعيين الفرد كـ VIP بنجاح."
                : "تم إزالة VIP من الفرد بنجاح.";

            return RedirectToAction("Index", "Family");
        }
        #region Pinding Requests
        public IActionResult PendingRequests()
        {
            var requests = _context.PendingFamilyMembers
                .Include(p => p.User)
                .Select(p => new PendingRequestViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    BirthYear = p.BirthYear,
                    DeathYear = p.DeathYear,
                    IsDead = p.IsDead,
                    ParentId = p.ParentId,
                    RequestDate = p.RequestDate,
                    UserFullName = p.User.FullName,
                    NationalIdCard = p.NationalIdCard,
                    Phone = p.Phone,
                    Gender = p.Gender,
                    ImageUrl = p.ImageUrl
                })
                .ToList();

            return View(requests);
        }

        // ✅ الموافقة على الطلب ونقله إلى FamilyMembers
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult ApproveRequest(int id)
        {
            var request = _context.PendingFamilyMembers.Find(id);
            if (request == null)
                return NotFound();

            if (request.OriginalId != null) {
                var member = _context.FamilyMembers.FirstOrDefault(m => m.Id == request.OriginalId);
                if (member == null)
                {
                    return NotFound();
                }
                // تحديث البيانات في family
                member.Name = request.Name;
                member.BirthYear = request.BirthYear;
                member.DeathYear = request.DeathYear;
                member.IsDead = request.IsDead;
                member.ParentId = request.ParentId;
                member.nationalIdCard = request.NationalIdCard;
                member.phone = request.Phone;
                member.gender = request.Gender;
                member.ImageUrl = request.ImageUrl;

            }
            else
            {
                // نقل البيانات من pending إلى family
                var member = new FamilyMember
                {
                    Name = request.Name,
                    BirthYear = request.BirthYear,
                    DeathYear = request.DeathYear,
                    IsDead = request.IsDead,
                    ParentId = request.ParentId,
                    nationalIdCard = request.NationalIdCard,
                    phone = request.Phone,
                    gender = request.Gender,
                    ImageUrl = request.ImageUrl

                };

                _context.FamilyMembers.Add(member);
            }

            _context.PendingFamilyMembers.Remove(request);
            _context.SaveChanges();

            return RedirectToAction("PendingRequests");
        }

        // ✅ رفض الطلب وحذفه من pending
        [HttpPost]
        public IActionResult RejectRequest(int id)
        {
            var request = _context.PendingFamilyMembers.Find(id);
            if (request == null)
                return NotFound();

            _context.PendingFamilyMembers.Remove(request);
            _context.SaveChanges();

            return RedirectToAction("PendingRequests");
        }


        #endregion
        private string SaveImage(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;
            var extension = Path.GetExtension(imageFile.FileName).ToLower();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException("الرجاء اختيار صورة بصيغة JPG أو PNG فقط.");
            }
            var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var path = Path.Combine(_env.WebRootPath, "images", fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }
            return "/images/" + fileName;
        }
    }
}

