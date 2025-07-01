using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersService.BussinessLogicLayer.DTO
{
    public class OrderResponse
    {
        public Guid OrderId { get; set; }
        public Guid UserId { get; set; }
        public decimal TotalBill { get; set; }
        public DateTime DateOfOrder { get; set; }
        public List<OrderItemResponse> OrderItems { get; set; }
    }
}
