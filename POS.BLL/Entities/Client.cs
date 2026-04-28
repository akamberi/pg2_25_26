using POS.Utilities;

namespace POS.BLL.Entities
{
    public class Client
    {
        public string Name { get; set; }
        private string _id;
        public string Id
        {
            get => _id;
            set => _id = value;
        }
    }
}
