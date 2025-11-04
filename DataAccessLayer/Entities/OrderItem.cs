using MongoDB.Bson.Serialization.Attributes;

namespace OrdersMicroservice.DataAccessLayer.Entities
{
    public class OrderItem
    {
        [BsonId]
        public Guid _id { get; set; }

        public Guid ProductID { get; set; }

        [BsonRepresentation(MongoDB.Bson.BsonType.Decimal128)]
        public decimal UnitPrice { get; set; }
        [BsonRepresentation(MongoDB.Bson.BsonType.Decimal128)]
        public decimal TotalPrice { get; set; }
        [BsonRepresentation(MongoDB.Bson.BsonType.Int32)]
        public int Quantity { get; set; }
    }
}