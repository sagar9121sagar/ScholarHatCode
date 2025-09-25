using Microsoft.EntityFrameworkCore;
using TodoProject.Domain;
using TodoProject.Repositories.Repositories.Contracts;

namespace TodoProject.Repositories.Repositories.Concrete
{
    public class UserRepository : IUserRepository
    {

        private readonly TodoDbcontext _dbContext;

        public UserRepository(TodoDbcontext todoDbContext)
        {
            _dbContext = todoDbContext;
        }
      

        public async Task<User> GetUserdetailsAsync(string username, string password)
        {
            var userDetails = await _dbContext.Users.Where(
                        X => X.UserName == username && X.Password == password && X.IsActive == true).FirstOrDefaultAsync();

            return userDetails;
        }
    }
}
