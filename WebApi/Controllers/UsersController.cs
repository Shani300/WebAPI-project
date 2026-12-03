using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;
using Zxcvbn;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {
        private readonly IUsersServices _usersServices;
        private readonly ILogger<UsersController> _logger;
        private readonly IMapper _mapper;

        private IPasswordValidity _passwordService;

        public UsersController(IUsersServices usersServices, ILogger<UsersController> logger, IMapper mapper, IPasswordValidity passwordService)
        {
            _usersServices = usersServices;
            _logger = logger;
            _mapper = mapper;
            _passwordService = passwordService;
            _logger.LogInformation($"Appliction works : {DateTime.Now}");
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Get(int id)
        {
            User user = await _usersServices.GetUserByID(id);
            if (user != null)
            {
                UserDTOResponse userDTO=_mapper.Map<UserDTOResponse>(user);
                return Ok(userDTO);
            }
            return NotFound();
        }

        // POST api/<UsersController>
        [HttpPost("login")]
        public async Task<ActionResult<UserDTOResponse>> PostLogin([FromBody] LoginUserDTO loginUserDTO)
        {
            LoginUser loginUser=_mapper.Map<LoginUser>(loginUserDTO);
            User user = await _usersServices.Login(loginUser);
            if (user != null)
            {
                _logger.LogInformation($"Login attempted with User Name: {loginUser.Email}, and password: {loginUser.Password}");
                UserDTOResponse userDTO=_mapper.Map<UserDTOResponse>(user);
                return Ok(userDTO);
            }
            return NotFound();
        }

        [HttpPost("signUp")]
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] UserDTORequest userDTO)
        {
            User user= _mapper.Map<User>(userDTO);
            user = await _usersServices.SignUp(user);
            if (user == null)
                return BadRequest();
            UserDTOResponse responseUser = _mapper.Map<UserDTOResponse>(user);
            return CreatedAtAction(nameof(Get), new { id = responseUser.Id }, responseUser);
        }




        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, UserDTORequest userToUpdate)
        {
            //The assignment asks to keep the password strength parameter in appsettings and read it with IConfiguration, not to write it in the code
            if (_passwordService.GetPasswordStrength(userToUpdate.Password) <= 2)
                return BadRequest("Weak password");
            try
            {
                User user=_mapper.Map<User>(userToUpdate);
                user.Id = id;
                if (_usersServices.UpdateUser(id, user) != null)
                    return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message,ex);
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
