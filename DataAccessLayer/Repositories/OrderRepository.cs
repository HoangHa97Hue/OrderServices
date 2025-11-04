using DataAccessLayer.Repositories;
using MongoDB.Driver;
using OrdersMicroservice.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersMicroservice.DataAccessLayer.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private IMongoCollection<OrderSumary> _orders;
        public OrderRepository(IMongoDatabase mongoDatabase)
        {
            _orders = mongoDatabase.GetCollection<OrderSumary>("orders");
        }
        public async Task<OrderSumary?> CreateOrder(OrderSumary orderSumary)
        {
            if(orderSumary == null)
            {
                return null;
            }

            orderSumary.OrderID = Guid.NewGuid();
            orderSumary._id = orderSumary.OrderID; // check

            await _orders.InsertOneAsync(orderSumary);
            return orderSumary;
        }

        //public Task<OrderItem?> CreateOrderItem(OrderItem orderItem)
        //{
        //    if (orderItem == null)
        //    {
        //        return null;
        //    }

        //    orderItem._id = Guid.NewGuid();
        //    await _orders.InsertOneAsync(orderSumary);
        //    return orderSumary;
        //}

        public async Task<bool> DeleteOrder(Guid orderId)
        {
            FilterDefinition<OrderSumary> filterDefinition = Builders<OrderSumary>.Filter.Eq(order => order.OrderID, orderId);
            OrderSumary existingOrder = (await _orders.FindAsync(filterDefinition)).FirstOrDefault();

            if (existingOrder == null)
            {
                return false;
            }

            DeleteResult deleteResult = await _orders.DeleteOneAsync(Builders<OrderSumary>.Filter.Eq(target => target.OrderID ,orderId));
            return deleteResult.DeletedCount > 0 ? true : false;
        }

        public async Task<OrderSumary?> GetOrderByCondition(FilterDefinition<OrderSumary> filter)
        {
                return (await _orders.FindAsync(filter)).FirstOrDefault();
        }

        //public Task<OrderSumary?> GetOrderItem(Guid orderItemId)
        //{
        //    throw new NotImplementedException();
        //}


        //public Task<List<OrderItem>> GetOrderItemsWithCondition(FilterDefinition<OrderItem> filterDefinition)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<OrderItem?> GetOrderItemWithCondition(FilterDefinition<OrderSumary> filterDefinition)
        //{
        //    throw new NotImplementedException();
        //}

        public async Task<IEnumerable<OrderSumary?>> GetOrders()
        {
            var count = await _orders.CountDocumentsAsync(Builders<OrderSumary>.Filter.Empty);
            Console.WriteLine($"Total documents in collection: {count}");
            return (await _orders.FindAsync(Builders<OrderSumary>.Filter.Empty)).ToList();
        }

        public async Task<IEnumerable<OrderSumary?>> GetOrdersByCondition(FilterDefinition<OrderSumary> filter)
        {
            if(filter == null)
            {
                return (await _orders.FindAsync(Builders<OrderSumary>.Filter.Empty)).ToList();
            }

            return (await _orders.FindAsync(filter)).ToList();

        }

        public async Task<OrderSumary?> UpdateOrder(OrderSumary orderSumary)
        {
            if(orderSumary == null)
            {
                return null;
            }

            FilterDefinition<OrderSumary> filterDefinition = Builders<OrderSumary>.Filter.Eq(order => order.OrderID, orderSumary.OrderID);

            OrderSumary existingOrder = (await _orders.FindAsync(filterDefinition)).FirstOrDefault();
            if (existingOrder == null)
            {
                return null;
            }

            orderSumary._id = existingOrder._id;

            ReplaceOneResult replaceOneResult = await _orders.ReplaceOneAsync<OrderSumary>(order => order.OrderID == orderSumary.OrderID ,orderSumary);
            return replaceOneResult.ModifiedCount > 0 ? orderSumary : null;
        }

        //public Task<OrderItem?> UpdateOrderItem(OrderItem orderItem)
        //{
        //    throw new NotImplementedException();
        //}

    }
}
