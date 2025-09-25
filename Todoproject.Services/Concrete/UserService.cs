using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using todoProject.Models;
using Todoproject.Services.Contracts;
using Todoproject.Services.Mapper;
using TodoProject.Repositories.Repositories.Contracts;

namespace Todoproject.Services.Concrete
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository) {
            _userRepository = userRepository;
        }

        public async Task<UserresponceModel> GetUser(string username, string password)
        {
            var userDetails = await _userRepository.GetUserdetailsAsync(username, password);
            //maping
            if (userDetails == null)
            {
                throw new Exception("Invalid credentials passed");
            }
            return userDetails.ToUser();
        }
    }
}
