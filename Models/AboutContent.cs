using System.ComponentModel.DataAnnotations;


namespace Famıly_Tree.Models
{
 
        public class AboutContent
        {
            [Key]
            public int Id { get; set; }

            [Required]
            public string Title { get; set; }

            [Required]
            public string Description { get; set; }
        }
    }


