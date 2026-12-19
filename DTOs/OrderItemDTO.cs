using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record OrderItemDTOResponse(int Id, int ProductId, int Quantity, string ProductName, decimal Price);

    public record OrderItemDTORequest([Range(1, int.MaxValue)] int ProductId, [Range(1, int.MaxValue)] int Quantity);
}
