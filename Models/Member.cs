using System.Text.Json.Serialization;

namespace Famıly_Tree.Models
{
    public class FamilyMember
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public int? BirthYear { get; set; }
        public int? DeathYear { get; set; }
       
        public string ? nationalIdCard {  get; set; }
        public bool IsDead { get; set; }
        public int? ParentId { get; set; }
        public FamilyMember Parent { get; set; }
        public IEnumerable<FamilyMember> Children { get; set; }
        public string? phone {  get; set; }
        public bool IsVIP { get; set; } = false;
        public string gender { get; set; }
        public string? ImageUrl { get; set; }
        
    }
}
