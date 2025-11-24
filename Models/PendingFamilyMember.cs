using System.ComponentModel.DataAnnotations;

namespace Famıly_Tree.Models
{

    public class PendingFamilyMember
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public int? BirthYear { get; set; }

        public int? DeathYear { get; set; }

        public bool IsDead { get; set; }

        public int? ParentId { get; set; }

        public string? NationalIdCard { get; set; }

        public string? Phone { get; set; }

        public string Gender { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.Now;

        public string? ImageUrl { get; set; }
        // علشان نعرف مين اللي مقدم الطلب
        public string UserId { get; set; }

        public ApplicationUser User { get; set; }
        public int? OriginalId { get; set; } // حفظ ID الأصلي لتحديثه لاحقًا
    }
}


