using POS.Enums;

namespace POS.BLL.Entities
{
    public class User : Person
    {
        public DateTime StartDate { get; set; }
        public Role Role { get; set; }
    }
}
