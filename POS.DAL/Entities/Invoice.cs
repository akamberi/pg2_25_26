namespace POS.DAL.Entities
{
    public class Invoice
    {
        public int Id { get; set; }
        public DateTime CreatedOn { get; set; }

        public int VendorId { get; set; }
        public Vendor? Vendor { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public decimal TotalAmount { get; set; }

        public ICollection<InvoiceItem> Items { get; set; }
    }
    public class InvoiceItem
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
