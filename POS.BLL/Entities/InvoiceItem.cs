namespace POS.BLL.Entities
{
    public class InvoiceItem
    {
        public Product Product { get; set; }
        public double Quantity { get; set; }
        public double Price { get; set; }
    }
}
