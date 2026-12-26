using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record OrderItemDTOResponse(int Id, int ProductId, int Quantity, string ProductName, decimal Price);

    public record OrderItemDTORequest(int ProductId,int Quantity);
}
