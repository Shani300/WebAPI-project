using Microsoft.AspNetCore.Mvc;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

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

        //The client calls api/password/checkPassword (and api/users/checkPassword in another script), which no controller declares: which route should the client use?
        // POST api/<PasswordController>
        [HttpPost]
        public ActionResult<int> Post([FromBody] string password)
        {
            return Ok(_passwordValidity.GetPasswordStrength(password));
        }

    }
}
