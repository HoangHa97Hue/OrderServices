namespace BussinessLogicLayer.DTO
{
    public class ProductDTO
    {
        public Guid ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? Category { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal QuantityOfStock { get; set; }
    }
}