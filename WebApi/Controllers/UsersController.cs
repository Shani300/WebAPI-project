using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {
        private readonly IUsersServices _usersServices;
        private readonly ILogger<UsersController> _logger;
        private readonly IMapper _mapper;

        public UsersController(IUsersServices usersServices, ILogger<UsersController> logger, IMapper mapper)
        {
            _usersServices = usersServices;
            _logger = logger;
            _mapper = mapper;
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
                _logger.LogInformation($"Login attempted with User Name: {loginUser.Email}");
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
        public async Task<ActionResult> Put(int id, UserDTORequest userToUpdate)
        {
            if (await _usersServices.GetUserByID(id) == null)
                return NotFound();
            User user = _mapper.Map<User>(userToUpdate);
            User updatedUser = await _usersServices.UpdateUser(id, user);
            if (updatedUser == null)
                return BadRequest();
            return NoContent();
        }


    }
}
