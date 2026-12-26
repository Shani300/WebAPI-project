using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        private readonly IPasswordValidity _passwordValidity;

        public PasswordController(IPasswordValidity passwordValidity)
        {
            _passwordValidity = passwordValidity;
        }

        // POST api/<PasswordController>
        [HttpPost]
        public ActionResult<int> Post([FromBody] string password)
        {
            if (password == null)
                return BadRequest();
            return Ok(_passwordValidity.GetPasswordStrength(password));
        }

    }
}
