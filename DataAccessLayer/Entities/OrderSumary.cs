using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersMicroservice.DataAccessLayer.Entities
{
    public class OrderSumary
    {
        [BsonId]
        public Guid _id { get; set; }

        public Guid OrderID { get; set; }
        
        public Guid UserID { get; set; }

        [BsonRepresentation(MongoDB.Bson.BsonType.Decimal128)]
        public decimal TotalBill { get; set; }

        public DateTime OrderDate { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
