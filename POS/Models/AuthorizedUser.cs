using POS.DAL.Entities;
using POS.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Models
{
    internal class AuthorizedUser
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public UserType Role { get; set; }
    }
}
