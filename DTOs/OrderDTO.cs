using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record OrderDTOResponse(int Id, DateTime Date, decimal OrderSum, int UserId, ICollection<OrderItemDTOResponse> OrderItems);

    public record OrderDTORequest([Range(1, int.MaxValue)] int UserId, [MinLength(1)] ICollection<OrderItemDTORequest> OrderItems);
}
