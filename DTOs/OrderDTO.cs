using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public decimal OrderSum { get; set; }

        public int UserId { get; set; }

        public OrderDTO(int Id, DateTime Date, decimal OrderSum, int UserId)
        {
            this.Id = Id;
            this.Date = Date;
            this.OrderSum = OrderSum;
            this.UserId = UserId;

        }
    }

    public class OrderDTOResponse : OrderDTO
    {
        public ICollection<OrderItemDTO> OrderItems { get; set; } = new List<OrderItemDTO>();
        public OrderDTOResponse(int Id, DateTime Date, decimal OrderSum, int UserId, ICollection<OrderItemDTO> OrderItems) : base(Id, Date, OrderSum, UserId)
        {
            this.OrderItems = OrderItems;
        }
    }
    public class OrderDTORequest : OrderDTO
    {
        public ICollection<OrderItemDTO> OrderItems { get; set; } = new List<OrderItemDTO>();
        public OrderDTORequest(int Id, DateTime Date, decimal OrderSum, int UserId, ICollection<OrderItemDTO> OrderItems) : base(Id, Date, OrderSum, UserId)
        {
            this.OrderItems = OrderItems;
        }
    }

}
