namespace product_UserMangement.Models
{
    public class Invoice
    {
        public int Id { get; set; }              
        public DateTime InvoiceDate { get; set; } 
        public int CustomerId { get; set; }      
        public float TotalAmount { get; set; }  
       

        // Navigation Properties
        public Customer Customer { get; set; }
        public ICollection<InvoiceItem> InvoiceItems { get; set; }
    }
}
