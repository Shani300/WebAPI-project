using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record UserDTOResponse(int Id,string Email,string FirstName,string LastName/*,ICollection<OrderDTOResponse> Orders*/);

    public record UserDTORequest([Required, EmailAddress] string Email,[Required]string Password, [Required] string FirstName,[Required] string LastName);
}
