using MongoDB.Driver;
using OrdersMicroservice.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories
{
    public interface IOrderRepository
    {
        public Task<IEnumerable<OrderSumary>> GetOrders();
        public Task<IEnumerable<OrderSumary>> GetOrdersByCondition(FilterDefinition<OrderSumary> filter);  //dung ienumeable
        public Task<OrderSumary> GetOrderByCondition(FilterDefinition<OrderSumary> filter);
        //public Task<List<OrderItem>> GetOrderItemsWithCondition(FilterDefinition<OrderItem> filterDefinition);
        //public Task<OrderItem?> GetOrderItemWithCondition(FilterDefinition<OrderSumary> filterDefinition);
        public Task<bool> DeleteOrder(Guid orderId);
        //public Task<OrderSumary> GetOrderItem(Guid orderItemId);
        public Task<OrderSumary> CreateOrder(OrderSumary orderSumary);
        //public Task<OrderItem> CreateOrderItem(OrderItem orderItem);
        public Task<OrderSumary> UpdateOrder(OrderSumary orderSumary);
        //public Task<OrderItem> UpdateOrderItem(OrderItem orderItem);

    }
}
