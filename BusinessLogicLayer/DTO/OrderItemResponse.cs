using MongoDB.Bson.Serialization.Attributes;

namespace OrdersMicroservice.BussinessLogicLayer.DTO
{
    public class OrderItemResponse
    {
        public Guid ProductID { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public int Quantity { get; set; }
    }
}