namespace POS.BLL.Entities
{
    public class InvoiceBLL
    {
        public int Id { get; internal set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public VendorBLL Vendor { get; set; }
        public Person User { get; set; }
        public decimal TotalAmount { get; set; }
        public List<InvoiceItemBLL> Items { get; set; }
    }
    public class InvoiceItemBLL
    {
        private decimal _price;

        public int Id { get; internal set; }
        public ProductBLL Product { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Cmimi nuk mund te jete vlere negative!");
                _price = value;
            }
        }
    }
}
