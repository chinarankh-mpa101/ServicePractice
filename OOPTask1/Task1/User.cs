using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }

        public User(int id, string userName, string email)
        {
            Id = id;
            UserName = userName;
            Email = email;

        }
    
    }
}
