using Microsoft.AspNetCore.Identity;

namespace Famıly_Tree.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName {  get; set; }
        public bool CanAccessDonationPage { get; set; } // صلاحية الوصول لصفحة التبرع


    }
}