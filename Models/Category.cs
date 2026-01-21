using System.ComponentModel.DataAnnotations;

namespace product_UserMangement.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required (ErrorMessage ="Name Required") , 
            MaxLength(50 ,ErrorMessage ="Name Must be less than 50")]
        public string Name { get; set; }

        //To link Category to Admin who created it
        public string AdminId { get; set; } // FK
        public Admin Admin { get; set; }    // Navigation property
        public ICollection<Product> Products { get; set; }
    }
}
