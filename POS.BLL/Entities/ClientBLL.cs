namespace POS.BLL.Entities
{
    public class ClientBLL
    {
        private string _name;
        private string _phoneNo;

        public int Id { get; internal set; }
        public decimal TotalSpent { get; set; }
        public string Name
        {
            get => _name; set
            {
                if (value.Length > 200)
                    throw new ArgumentException("Emri nuk mund te jete mbi 200 karaktere!");
                _name = value;
            }
        }

        public string PhoneNo
        {
            get => _phoneNo;
            set
            {
                if (value.Contains("+") && !value.StartsWith("+"))
                    throw new ArgumentException("Numri i telefonit mund te filloje me +");
                foreach (var ch in value)
                {
                    if (char.IsDigit(ch) || ch == '+' || ch == ' ')
                        continue;
                    else
                    {
                        throw new ArgumentException("Numri i telefonit mund te permbaje vetem + ose numra");
                    }
                }
                _phoneNo = value;
            }
        }
    }
}
