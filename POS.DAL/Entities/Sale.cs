namespace POS.DAL.Entities
{
    public class SaleItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int SaleId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
    }
    public class Sale
    {
        public int Id { get; set; }
        public DateTime CreatedOn { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; }

        public ICollection<SaleItem> Items { get; set; }
    }
}
