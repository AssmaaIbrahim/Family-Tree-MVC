using System.Text.Json.Serialization;

namespace Famıly_Tree.ViewModel
{
    public class CreateMemberViewModel
    {
      
            public string Name { get; set; }

            public int? BirthYear { get; set; }

            public int? DeathYear { get; set; }

            public string? NationalIdCard { get; set; }

            public bool IsDead { get; set; } = false;

            public string? Phone { get; set; }
            public string Gender { get; set; }
            public int? ParentId { get; set; }



            public IFormFile? ImageFile { get; set; }
        

    }
}
