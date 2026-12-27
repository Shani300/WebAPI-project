using Repository;
using Entities;
using Microsoft.Extensions.Configuration;

namespace Services
{
    public class UsersServices : IUsersServices
    {
        private readonly IUsersRepository _usersRepository;
        private readonly IPasswordValidity _passwordValidity;
        private readonly IConfiguration _configuration;

        public UsersServices(IUsersRepository usersRepository, IPasswordValidity passwordValidity, IConfiguration configuration)
        {
            _usersRepository = usersRepository;
            _passwordValidity = passwordValidity;
            _configuration = configuration;
        }

        public async Task<User> Login(LoginUser loginUser)
        {
            User user =await _usersRepository.Login(loginUser);
            if (user != null)
                return user;
            return null;
        }

        public async Task<User> SignUp(User user)
        {
            if (!IsPasswordStrongEnough(user.Password))
                return null;
            return await _usersRepository.AddUser(user);
        }

        public async Task<User> GetUserByID(int id)
        {
            return await _usersRepository.GetUserByID(id);
        }


        public async Task<User> UpdateUser(int id, User user)
        {
            if (!IsPasswordStrongEnough(user.Password))
                return null;
            return await _usersRepository.UpdateUser(id, user);
        }

        private bool IsPasswordStrongEnough(string password)
        {
            return _passwordValidity.GetPasswordStrength(password) >= PasswordStrength.GetMinimumScore(_configuration);
        }

    }
}
