namespace Famıly_Tree.ViewModel
{

        public class PendingRequestViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int? BirthYear { get; set; }
            public int? DeathYear { get; set; }
            public bool IsDead { get; set; }
            public int? ParentId { get; set; }
            public DateTime RequestDate { get; set; }
            public string UserFullName { get; set; }
            public string? NationalIdCard { get; set; }
            public string? Phone { get; set; }
            public string Gender { get; set; }
            public string? ImageUrl { get; set; }
    
        }
    

}
