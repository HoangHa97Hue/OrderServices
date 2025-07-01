using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderServices.DataAccessLayer.Entities
{
    public class OrderSumary
    {
        [BsonId]
        public Guid Id { get; set; }
        [BsonId]
        public Guid OrderId { get; set; }
        [BsonId]
        public Guid UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime DateOfOrder { get; set; }
        public List<OrderItem> OrderItems { get; set; }
    }
}
