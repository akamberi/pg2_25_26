namespace POS.BLL.Entities
{
    public class SaleItemBLL
    {
        private decimal _price;

        public int Id { get; internal set; }
        public ProductBLL Product { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price
        {
            get => _price; set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Nuk lejohet vlere negative per cmimin!");
                _price = value;
            }
        }
        public decimal Total => Quantity * Price;
    }

    public class SaleBLL
    {
        public int Id { get; internal set; }
        public DateTime CreatedOn { get; set; }
        public Person User { get; set; }
        public ClientBLL Client { get; set; }
        public List<SaleItemBLL> Items { get; set; }
        public decimal TotalAmount => Items?.Sum(x => x.Total) ?? 0;
    }
}
