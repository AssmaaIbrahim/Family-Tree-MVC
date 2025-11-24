
    using System.ComponentModel.DataAnnotations;

    namespace Famıly_Tree.Models
    {

        public class DonationContent
        {
            [Key]
            public int Id { get; set; }

            [Required]
            public string Title { get; set; }

            [Required]
            public string Description { get; set; }

            // New fields
            public string VodafoneNumber { get; set; }

            public string BankAccount { get; set; }
        }
    
}


