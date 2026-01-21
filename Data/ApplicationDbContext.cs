using Microsoft.AspNetCore.Identity;
using product_UserMangement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace product_UserMangement.Data
{
    public class ApplicationDbContext :IdentityDbContext<Admin>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
         : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }

        public DbSet<Category> Categories { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // مهم لو هتستخدمي Identity

            // ==============================
            // Customer ↔ Invoice (One-to-Many)
            // ==============================
            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Customer)
                .WithMany(c => c.Invoices)
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.Cascade); 

            // ==============================
            // Invoice ↔ InvoiceItem (One-to-Many)
            // ==============================
            modelBuilder.Entity<InvoiceItem>()
                       .HasOne(ii => ii.Invoice)
                       .WithMany(i => i.InvoiceItems)
                       .HasForeignKey(ii => ii.InvoiceId)
                       .OnDelete(DeleteBehavior.Cascade);

            // ==============================
            // InvoiceItem ↔ Product (Many-to-One)
            // ==============================
            modelBuilder.Entity<InvoiceItem>()
                .HasOne(ii => ii.Product)
                .WithMany()
                .HasForeignKey(ii => ii.ProductId)
                .OnDelete(DeleteBehavior.Restrict);


            // ==============================
            // Category ↔ Product (One-to-Many)
            // ==============================
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
