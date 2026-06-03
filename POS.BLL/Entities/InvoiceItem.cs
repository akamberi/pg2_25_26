namespace POS.BLL.Entities
{
    public class InvoiceItem
    {
        public Product Product { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
