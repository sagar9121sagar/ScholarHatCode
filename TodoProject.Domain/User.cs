using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoProject.Domain
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password{ get; set; }
        public string Fullname { get; set; }
        public bool IsAdmin { get; set; }   
        public bool IsActive {  get; set; }
    }
}
