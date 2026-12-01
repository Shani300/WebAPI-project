using Entity;

namespace Repository
{
    public interface IUsersRepository
    {
        Task<User> AddUser(User user);
        Task<User> GetUserByID(int id);
        Task<User> Login(LoginUser loginUser);
        Task<User> UpdateUser(int id,User userToUpdate);

        //The assignment asks all functions to use async/await: return Task<int> here, the name says Async but the return type is not a Task
        int RemoveUserAsync(int id);

    }
}