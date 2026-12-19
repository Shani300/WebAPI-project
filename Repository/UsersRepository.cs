using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Entity;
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
            if (!await _dbContext.Users.AnyAsync(user => user.Id == id))
                return null;
            userToUpdate.Id = id;
            _dbContext.Update(userToUpdate);
            await _dbContext.SaveChangesAsync();
            return userToUpdate;
        }


        public async Task<User> GetUserByID(int id)
        {
            User user = await _dbContext.Users.FindAsync(id);
            return user;
        }

        public async Task<int> RemoveUserAsync(int id)
        {
            User userToRemove = await GetUserByID(id);
            if(userToRemove==null) return -1;
            _dbContext.Remove(userToRemove);
            await _dbContext.SaveChangesAsync();
            return userToRemove.Id;
        }

    }
}
