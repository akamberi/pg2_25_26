namespace POS.DAL.Entities
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal TotalSpent { get; set; }
        public string PhoneNo { get; set; }
    }
}
