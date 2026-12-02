using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    //The build fails here (CS1514: { expected): a record without a body must end with ; after the closing parenthesis
    public record LoginUserDTO([Required] string Email, [Required] string Password)
    
}
