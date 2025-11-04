using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using OrdersMicroservice.BussinessLogicLayer.DTO;
using OrdersMicroservice.DataAccessLayer.Entities;
using OrdersMicroservices.SharedProject;
namespace OrdersMicroservice.BusinessLogicLayer.ServiceContracts
{
    public interface IOrdersService
    {
        public Task<Result<List<OrderResponse>>> GetOrders();
        public Task<Result<List<OrderResponse>>> GetOrdersWithCondition(FilterDefinition<OrderSumary> filterDefinition);
        //public Task<List<OrderResponse?>> GetOrdersByProductID(Guid ProductId);
        //public Task<OrderResponse?> GetOrdersByUserID(Guid userId);
        public Task<Result<OrderResponse>> GetOrderByCondition(FilterDefinition<OrderSumary> filterDefinition);
        //public Task<OrderResponse?> GetOrderByOrderId(string orderID);
        //public Task<List<OrderItemResponse?>> GetOrderItemsWithCondition(FilterDefinition<OrderItem> filterDefinition);
        //public Task<OrderItemResponse?> GetOrderItemWithCondition(FilterDefinition<OrderSumary> filterDefinition);
        //public Task<OrderItemResponse?> GetOrderItem(Guid orderItemId);
        public Task<Result<OrderResponse>> CreateOrder(OrderAddRequestDTO orderAddRequestDTO);
        //public Task<OrderItemResponse?> CreateOrderItem(OrderItemAddRequestDTO orderAddRequestDTO);
        public Task<Result<OrderResponse>> UpdateOrder(OrderUpdateRequestDTO orderAddRequestDTO);
        public Task<Result<OrderResponse>> DeleteOrder(Guid orderID);
        //public Task<OrderItemResponse?> UpdateOrderItem(OrderItemUpdateRequestDTO orderAddRequestDTO);
    }
}
