using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using todoProject.Models;
using TodoProject.Domain;

namespace Todoproject.Services.Mapper
{
    public static class UserMappingModel
    {
        public static UserresponceModel ToUser(this User user)
        {
            return new UserresponceModel
            {
                CompletName = user.Fullname,
                id = user.Id,
                IsAdmin = user.IsAdmin,
                Email = user.UserName
            };
        }
    }
}
