using AutoMapper;
using BussinessLogicLayer.DTO;
using BussinessLogicLayer.HttpClients;
using DataAccessLayer.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Mysqlx.Crud;
using OrdersMicroservice.BusinessLogicLayer.ServiceContracts;
using OrdersMicroservice.BussinessLogicLayer.DTO;
using OrdersMicroservice.BussinessLogicLayer.Validators;
using OrdersMicroservice.DataAccessLayer.Entities;
using OrdersMicroservices.SharedProject;
using Serilog;
using Serilog.Events;
using SharedProject.CustomExceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BussinessLogicLayer.ServiceContracts
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<OrderAddRequestDTO> _orderAddRequestValidator;
        private readonly IValidator<OrderItemAddRequestDTO> _orderItemAddRequestValidator;
        private readonly IValidator<OrderUpdateRequestDTO> _orderUpdateRequestValidator;
        private readonly IValidator<OrderItemUpdateRequestDTO> _orderItemUpdateRequestValidator;
        private readonly ILogger<OrdersService> _logger;
        private ProductServiceClient _productServiceClient;
        //private UserServiceClient _userServiceClient;

        public OrdersService(IOrderRepository orderRepository, IMapper mapper, IValidator<OrderAddRequestDTO> orderAddRequestValidator,
            IValidator<OrderItemUpdateRequestDTO> orderItemUpdateRequestValidator, IValidator<OrderUpdateRequestDTO> orderUpdateRequestValidator,
            IValidator<OrderItemAddRequestDTO> orderItemAddRequestValidator, ILogger<OrdersService> logger, ProductServiceClient productServiceClient
            //, UserServiceClient userServiceClient)
            )
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _orderAddRequestValidator = orderAddRequestValidator;
            _orderItemUpdateRequestValidator = orderItemUpdateRequestValidator;
            _orderUpdateRequestValidator = orderUpdateRequestValidator;
            _orderItemAddRequestValidator = orderItemAddRequestValidator;
            _logger = logger;
            _productServiceClient = productServiceClient;
            //_userServiceClient = userServiceClient;
        }
        public async Task<Result<OrderResponse>> CreateOrder(OrderAddRequestDTO orderAddRequestDTO)
        {
            try
            {
                if (orderAddRequestDTO == null)
                    return Result<OrderResponse>.Fail("Order can not be null");

                //validate dto
                ValidationResult validationResult = await _orderAddRequestValidator.ValidateAsync(orderAddRequestDTO);
                if (!validationResult.IsValid)
                {
                    string errorMessage = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    return Result<OrderResponse>.Fail(errorMessage);
                }


                foreach (OrderItemAddRequestDTO orderItemAddRequestDTO in orderAddRequestDTO.OrderItems)
                {
                    ValidationResult orderItemValidationResult = await _orderItemAddRequestValidator.ValidateAsync(orderItemAddRequestDTO);
                    if (!orderItemValidationResult.IsValid)
                    {
                        string errorMessage = string.Join(", ", orderItemValidationResult.Errors.Select(e => e.ErrorMessage));
                        return Result<OrderResponse>.Fail($"{errorMessage}");
                    }

                    ProductDTO? productExisting = await _productServiceClient.GetProductByProductID(orderItemAddRequestDTO.ProductID);
                    
                }

                //validate UserID  ??? co can phai try catch o day khong, hoi bi lap try catch roi
                //UserDTO? userExisting = await _userServiceClient.GetUserByUserID(orderAddRequestDTO.UserId);
                //if (userExisting == null)
                //{
                //    _logger.LogWarning("Invalid UserID");
                //    return Result<OrderResponse>.Fail("Invalid UserID");
                //}

                OrderSumary? orderSumary = _mapper.Map<OrderAddRequestDTO, OrderSumary>(orderAddRequestDTO); // itinvoke mapper for OrderItem Too

                if (orderSumary == null) return Result<OrderResponse>.Fail($"Can not mapp between dto and entity");
                foreach (OrderItem orderItem in orderSumary.OrderItems)
                {
                    orderItem.TotalPrice = orderItem.Quantity * orderItem.UnitPrice;
                }

                orderSumary.TotalBill = orderSumary.OrderItems.Sum(item => item.TotalPrice);

                OrderSumary? addedOrder = await _orderRepository.CreateOrder(orderSumary);

                if (addedOrder == null)
                {
                    return Result<OrderResponse>.Fail("Add order uncessfully");
                }
                OrderResponse? addedOrderResponse = _mapper.Map<OrderSumary, OrderResponse>(addedOrder);
                return Result<OrderResponse>.Ok(addedOrderResponse);
            }
            //validate ProductId
            catch (ProductNotFoundException ex)
            {
                _logger.LogWarning($"Product not found during order creation: {ex.Message}");
                return Result<OrderResponse>.Fail($"Product not found during order creation: {ex.Message}");
            }
            catch (UserNotFoundException ex)
            {
                _logger.LogWarning($"User validation failed: {ex.Message}");
                return Result<OrderResponse>.Fail($"Product not found during order creation: {ex.Message}");
            }
            catch (FallBackPoliciesUnavailableException ex)
            {
                _logger.LogWarning($"FallBackPoliciesUnavailableException: {ex.Message}");
                return Result<OrderResponse>.Fail($"FallBackPoliciesUnavailableException: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Invalid argument during order creation: {ex.Message}");
                return Result<OrderResponse>.Fail($"Invalid argument during order creation: {ex.Message}");
            }
            //catch network/technical exceptions
            catch (HttpRequestException ex)
            {
                _logger.LogWarning($"Product not found during order creation: {ex.Message}");
                return Result<OrderResponse>.Fail("Network error occurred. Please try again later.");
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                _logger.LogWarning(ex, "Timeout during product validation");
                return Result<OrderResponse>.Fail("Timeout during product validation, please try again later.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Error occured when processing request",ex);
                return Result<OrderResponse>.Fail("Error occured when processing request");
            }
        }

        public async Task<Result<OrderResponse>> DeleteOrder(Guid orderID)
        {
            try
            {
                bool isDeleted = await _orderRepository.DeleteOrder(orderID);
                if (isDeleted)
                {
                    return Result<OrderResponse>.Ok(null);
                }
                return Result<OrderResponse>.Fail("Delete order uncessfully");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Bussiness logic error in DeleteOrder");
                return Result<OrderResponse>.Fail("Prcessing Fail");
            }
        }

        public async Task<Result<OrderResponse>> GetOrderByCondition(FilterDefinition<OrderSumary> filterDefinition)
        {
            try
            {

                OrderSumary? orderSumary = await _orderRepository.GetOrderByCondition(filterDefinition);
                if (orderSumary == null)
                {
                    return Result<OrderResponse>.Fail("Order not found");
                }

                OrderResponse? orderResponse = _mapper.Map<OrderResponse>(orderSumary);
                return Result<OrderResponse>.Ok(orderResponse);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Bussiness logic error in GetOrdersWithCondition");
                return Result<OrderResponse>.Fail("Prcessing Fail");
            }

        }

        public async Task<Result<List<OrderResponse>>> GetOrders()
        {
            try
            {
                _logger.LogWarning("Processing orders query");
                IEnumerable<OrderSumary> listOrder = await _orderRepository.GetOrders();

                if(listOrder == null)
                {
                    _logger.LogWarning("Repository returned null for List of Order");
                    return Result<List<OrderResponse>>.Fail("Orders list can not be fetched successfully");
                }

                IEnumerable<OrderResponse> orderResponses = _mapper.Map<IEnumerable<OrderResponse>>(listOrder);
                if (orderResponses == null)
                {
                    _logger.LogWarning("");
                    return Result<List<OrderResponse>>.Fail("Orders list can not be fetched successfully");
                }
                return Result<List<OrderResponse>>.Ok(orderResponses.ToList());
            } catch (Exception ex) 
            {
                _logger.LogError(ex, "Bussiness logic error in GetOrdersWithCondition");
                return Result<List<OrderResponse>>.Fail("Prcessing Fail");
            }
            
        }

        public async Task<Result<List<OrderResponse>>> GetOrdersWithCondition(FilterDefinition<OrderSumary> filterDefinition)
        {
            try
            {
                _logger.LogInformation("Gettings orders with filter condition");
                IEnumerable<OrderSumary> listOrder = (await _orderRepository.GetOrdersByCondition(filterDefinition)).ToList();

                if (listOrder == null)
                {
                    _logger.LogWarning("Repository returned null for filter condition");
                    return Result<List<OrderResponse>>.Fail("Failed to retrieve orders from database");
                }

                if (!listOrder.Any())
                {
                    _logger.LogWarning("Repository returned null for filter condition");
                    return Result<List<OrderResponse>>.Fail("No orders found matching the criteria");
                }

                // Filter out null records trước khi mapping
                var validOrders = listOrder.Where(order => order != null).ToList();

                if (validOrders.Count != listOrder.Count())
                {
                    _logger.LogWarning("Found {NullCount} null records in database query result",
                        listOrder.Count() - validOrders.Count);
                }

                List<OrderResponse> listOrderResponse = _mapper.Map<List<OrderResponse>>(validOrders);
                return Result<List<OrderResponse>>.Ok(listOrderResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting orders with condition");
                return Result<List<OrderResponse>>.Fail("An error occurred while processing your request");
            }
        }

        public async Task<Result<OrderResponse>> UpdateOrder(OrderUpdateRequestDTO orderUpdateRequestDTO)
        {
            try
            {
                //validate UserID
                //Validate ProductID is existing on Product server

                Result<OrderResponse> existingOrderResult = await GetOrderByCondition(Builders<OrderSumary>.Filter.Eq(order => order.OrderID, orderUpdateRequestDTO.OrderId));

                if (!existingOrderResult.Success)
                {
                    _logger.LogWarning("Can not check existing order based on OrderID");
                    return Result<OrderResponse>.Fail("Order does not exist");
                }

                ValidationResult orderUpdateValidationResult = await _orderUpdateRequestValidator.ValidateAsync(orderUpdateRequestDTO);

                if (!orderUpdateValidationResult.IsValid)
                {
                    _logger.LogWarning("Order update data is invalid");
                    return Result<OrderResponse>.Fail(string.Join(",", orderUpdateValidationResult.Errors.Select(order => order.ErrorMessage)));
                }

                foreach (OrderItemUpdateRequestDTO orderItemUpdateRequestDTO in orderUpdateRequestDTO.OrderItems)
                {
                    ValidationResult orderItemUpdateValidationResult = await _orderItemUpdateRequestValidator.ValidateAsync(orderItemUpdateRequestDTO);
                    if (!orderItemUpdateValidationResult.IsValid)
                    {
                        _logger.LogWarning("Order item update data is invalid");
                        return Result<OrderResponse>.Fail(string.Join(",", orderItemUpdateValidationResult.Errors.Select(order => order.ErrorMessage)));
                    }
                }

                OrderSumary orderSumary = _mapper.Map<OrderUpdateRequestDTO, OrderSumary>(orderUpdateRequestDTO);

                if (orderSumary == null) return Result<OrderResponse>.Fail($"Can not mapp between dto and entity");
                foreach (OrderItem orderItem in orderSumary.OrderItems)
                {
                    orderItem.TotalPrice = orderItem.Quantity * orderItem.UnitPrice;
                }

                orderSumary.TotalBill = orderSumary.OrderItems.Sum(item => item.TotalPrice);

                OrderSumary? orderAdded = await _orderRepository.UpdateOrder(orderSumary);  // questopm

                if (orderAdded != null)
                {
                    OrderResponse orderResponse = _mapper.Map<OrderSumary, OrderResponse>(orderAdded);
                    if (orderResponse != null)
                    {
                        return Result<OrderResponse>.Ok(orderResponse);
                    }
                    return Result<OrderResponse>.Fail("Error when mapping order entity to order response");
                }
                return Result<OrderResponse>.Fail("Update Order can not be updated successfully ");
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error occurred while update order");
                return Result<OrderResponse>.Fail("An error occurred while processing your request");
            }


        }

    }
}
