using System;
using System.Collections.Generic;
using System.Text;

namespace PRISM.Models
{
    public class Users
    {
        public int id { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string imap_password { get; set; }
    }
}
