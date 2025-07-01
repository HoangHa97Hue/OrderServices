using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrdersService.BussinessLogicLayer.DTO;
namespace BusinessLogicLayer.ServiceContracts
{
    public class IProductService
    {
        public Task<List<OrderResponse>> GetOrders();
        public Task<List<OrderResponse>> GetOrdersWithCondition();
        public Task<OrderResponse> GetOrderWithCondition();
        public Task<OrderItemResponse> GetOrderItem();
        public Task<List<OrderItemResponse> GetOrderItemsWithCondition();
    }
}
