using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record ProductDTOResponse(int Id, string ProductName,decimal Price,string Description, string ImageName,string CategoryName);

    public record ProductsPageDTOResponse(IEnumerable<ProductDTOResponse> Products, int TotalCount);

}
