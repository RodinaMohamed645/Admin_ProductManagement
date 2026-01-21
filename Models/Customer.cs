using System.ComponentModel.DataAnnotations;

namespace product_UserMangement.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Customer Name  is Required"),MaxLength(50,ErrorMessage ="Name Must be less than 50")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^(010|011|012)\d{8}$", ErrorMessage = "Phone number must start with 010, 011, or 012 and be 11 digits long")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Address is required"), 
            MaxLength(100, ErrorMessage = "Address must be less than 100 characters")]
        public string Address { get; set; }

        public string AdminId { get; set; } // FK
        public Admin Admin { get; set; }    // Navigation property
        public ICollection<Invoice>Invoices { get; set; }
    }
}
