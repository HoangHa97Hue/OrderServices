using MongoDB.Bson.Serialization.Attributes;

namespace OrderServices.DataAccessLayer.Entities
{
    public class OrderItem
    {
        [BsonId]
        public Guid Id { get; set; }

        [BsonId]
        public Guid ProductID { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal NumberOfItems { get; set; }
    }
}