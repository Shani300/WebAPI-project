using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Entities;
using System.Linq;

namespace Repository
{
    public class UsersRepository : IUsersRepository
    {

        MyShopContext _dbContext;
        public UsersRepository(MyShopContext myShopContext)
        {
            _dbContext = myShopContext;
        }

        public async Task<User> Login(LoginUser loginUser)
        {
            User user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == loginUser.Email && u.Password == loginUser.Password);
            return user;
        }

        public async Task<User> AddUser(User user)
        {
            await _dbContext.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateUser(int id,User userToUpdate)
        {
            User existingUser = await _dbContext.Users.FindAsync(id);
            if (existingUser == null)
                return null;
            userToUpdate.Id = id;
            _dbContext.Entry(existingUser).CurrentValues.SetValues(userToUpdate);
            await _dbContext.SaveChangesAsync();
            return existingUser;
        }


        public async Task<User> GetUserByID(int id)
        {
            return await _dbContext.Users.FindAsync(id);
        }

    }
}
