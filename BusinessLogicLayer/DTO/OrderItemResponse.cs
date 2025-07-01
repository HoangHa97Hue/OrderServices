using MongoDB.Bson.Serialization.Attributes;

namespace OrdersService.BussinessLogicLayer.DTO
{
    public class OrderItemResponse
    {
        public Guid ProductID { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal NumberOfItems { get; set; }
    }
}