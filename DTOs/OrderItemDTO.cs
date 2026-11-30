using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderItemDTO(int Id,int Quantity,string ProductName,decimal Price, string ImageName/*string Description*/);
}
