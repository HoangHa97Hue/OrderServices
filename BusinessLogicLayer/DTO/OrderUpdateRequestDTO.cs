using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersMicroservice.BussinessLogicLayer.DTO
{
    public class OrderUpdateRequestDTO
    {
        public Guid OrderId { get; set; }
        public Guid UserId { get; set; }
        //public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItemUpdateRequestDTO> OrderItems { get; set; } = new List<OrderItemUpdateRequestDTO>();
    }
}
