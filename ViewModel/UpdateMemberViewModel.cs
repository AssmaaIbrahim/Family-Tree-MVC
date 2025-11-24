using Famıly_Tree.Models;

namespace Famıly_Tree.ViewModel
{
    public class UpdateMemberViewModel
    {
              
        public int Id { get; set; }
        public int? ParentId { get; set; }

        public string Name { get; set; }
        public int? BirthYear { get; set; }
        public int? DeathYear { get; set; }
        public bool IsDead { get; set; }

        public string? ImageUrl { get; set; }
        public string? NationalIdCard { get; set; }
        public string? Phone { get; set; }

        public string Gender { get; set; }
        public bool? IsVIP { get; set; }


    }


}
