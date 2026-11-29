using Microsoft.AspNetCore.Mvc;
using Services;
using Entity;
using Zxcvbn;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {
        private readonly IUsersServices  _usersServices;
        private readonly ILogger<UsersController> _logger;
        //private IPasswordValidity _passwordService;

        public UsersController(IUsersServices  _usersServices,ILogger<UsersController> logger)
        {
            this._usersServices =  _usersServices;
            this._logger= logger;
            _logger.LogInformation($"Appliction works : {DateTime.Now}");
        }

        [HttpPost("checkPassword")]
        public int PasswordCheck([FromBody] Password password)
        {
            return Zxcvbn.Core.EvaluatePassword(password.PasswordValue).Score;
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> Get(int id)
        {
            User user= await _usersServices.GetUserByID(id);
            if(user!=null)  return Ok(user);
            return NotFound();
        }

        // POST api/<UsersController>
        [HttpPost("login")]
        public async Task<ActionResult<User>> PostLogin([FromBody] LoginUser loginUser)
        {
           
            User user = await _usersServices.Login(loginUser);
            if (user != null)
                {
                    _logger.LogInformation($"Login attempted with User Name: {loginUser.Email}, and password: {loginUser.Password}");
                    return Ok(user);
                }
            return NotFound();
        }

        [HttpPost("signUp")]
        public async Task<ActionResult<User>> Post([FromBody] User user)
        {
            user=await  _usersServices.SignUp(user);
            if (user==null)
                return BadRequest();
            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }




        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public ActionResult Put(int id,User userToUpdate)
        {
            if (Zxcvbn.Core.EvaluatePassword(userToUpdate.Password).Score <= 2)
                return BadRequest("Weak password");
            try
            {
                userToUpdate.Id = id;
                if (_usersServices.UpdateUser(id,userToUpdate)!=null)
                    return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return StatusCode(500);

        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
             _usersServices.RemoveUser(id);
        }


    }
}
