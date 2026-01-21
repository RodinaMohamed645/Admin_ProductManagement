namespace product_UserMangement.Models
{
    public class InvoiceItem
    {   
        public int Id { get; set; }         
        public int InvoiceId { get; set; }  
        public int ProductId { get; set; }  
        public int Quantity { get; set; }   
        public float UnitPrice { get; set; } 

       

        // Navigation Properties
        public Invoice Invoice { get; set; }
        public Product Product { get; set; }
    }
}
