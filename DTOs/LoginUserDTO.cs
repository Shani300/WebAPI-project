using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    //Is a ; missing at the end of this line? The record declaration needs it before the next line
    public record LoginUserDTO([Required] string Email, [Required] string Password)
    
}
