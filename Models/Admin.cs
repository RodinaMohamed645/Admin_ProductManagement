using Microsoft.AspNetCore.Identity;

namespace product_UserMangement.Models
{
    public class Admin: IdentityUser
    {
        public ICollection<Category> Categories { get; set; }
        public ICollection<Customer> Customers { get; set; }
    }
}
