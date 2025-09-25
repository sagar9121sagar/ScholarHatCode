using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using todoProject.Models;

namespace Todoproject.Services.Contracts
{
    public interface IUserService
    {
        Task<UserresponceModel> GetUser(string username, string password);
    }
}
