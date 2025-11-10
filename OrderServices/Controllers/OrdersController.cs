using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Mysqlx;
using Mysqlx.Crud;
using OrdersMicroservice.BusinessLogicLayer.ServiceContracts;
using OrdersMicroservice.BussinessLogicLayer.DTO;
using OrdersMicroservice.DataAccessLayer.Entities;
using OrdersMicroservices.SharedProject;
using Serilog;
using Serilog.Events;
using System.Threading.Tasks;
namespace OrderServices.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersService _ordersService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrdersService ordersService, ILogger<OrdersController> logger)
        {
            this._ordersService = ordersService;
            this._logger = logger;
        }

        //api/Get
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            _logger.LogInformation("GET /orders called");
            Result<List<OrderResponse>> orderResponseResult = await _ordersService.GetOrders();
            if (orderResponseResult.Success)
            {
                return Ok(orderResponseResult.Data);
            }
            return NotFound(orderResponseResult.ErrorMessage);
        }

        [HttpGet("search/orderid/{orderID}")]
        public async Task<IActionResult> GetOrderByOrderID(Guid orderID)
        {

            _logger.LogInformation("GET /orders called");
            FilterDefinition<OrderSumary> filter = Builders<OrderSumary>.Filter.Eq(temp => temp.OrderID, orderID);

            Result<List<OrderResponse>> orderResponseResult = await _ordersService.GetOrdersWithCondition(filter);
            if (orderResponseResult.Success)
            {
                return Ok(orderResponseResult.Data);
            }
            return NotFound(orderResponseResult.ErrorMessage);
        }

        [HttpGet("search/orderDate/{orderDate}")]
        public async Task<IActionResult> GetOrderByDate(DateTime orderDate)
        {

            _logger.LogInformation("GET /orders by date is called");
            
            // Convert input date to string format để match với DB
            string targetDateStr = orderDate.ToString("yyyy-MM-dd");

            // Tạo regex pattern để match date part
            var filter = Builders<OrderSumary>.Filter.Regex("OrderDate",   
                new MongoDB.Bson.BsonRegularExpression($"^{targetDateStr}"));

            Result<List<OrderResponse>> orderResponseResult = await _ordersService.GetOrdersWithCondition(filter);
            if (orderResponseResult.Success)
            {
                return Ok(orderResponseResult.Data);
            }
            return NotFound(orderResponseResult.ErrorMessage);
        }


        [HttpPost]
        public async Task<IActionResult> AddOrder(OrderAddRequestDTO orderAddRequestDTO)
        {
            if (orderAddRequestDTO == null)
            {
                return BadRequest("Invalid order request data");
            }
            
            //Result<OrderResponse> orderResponse = await _ordersService.CreateOrder(orderAddRequestDTO);
            Result<OrderResponse> orderResponseResult = await _ordersService.CreateOrder(orderAddRequestDTO)!;
            if (orderResponseResult == null || !orderResponseResult.Success)
            {
                return Problem(orderResponseResult.ErrorMessage);
            }

            return Created($"/api/orders/{orderResponseResult.Data.OrderId}", orderResponseResult.Data);
        }

        //[HttpPost]
        //public async Task<IActionResult> AddOrder(OrderAddRequestDTO orderAddRequestDTO)
        //{
        //    if (orderAddRequestDTO == null)
        //    {
        //        return BadRequest("Invalid order request data");
        //    }

        //    Result<OrderResponse> orderResponseResult = await _ordersService.CreateOrder(orderAddRequestDTO)!;
        //    if (orderResponseResult == null || !orderResponseResult.Success)
        //    {
        //        // map specific downstream/unavailable messages to 503
        //        var msg = orderResponseResult?.ErrorMessage ?? "An error occurred";
        //        if (msg.Contains("temporarily unavailable", StringComparison.OrdinalIgnoreCase)
        //            || msg.Contains("circuit", StringComparison.OrdinalIgnoreCase)
        //            || msg.Contains("Product service", StringComparison.OrdinalIgnoreCase))
        //        {
        //            // Return 503 Service Unavailable with minimal details + traceId
        //            var traceId = HttpContext.TraceIdentifier;
        //            var problem = new ProblemDetails
        //            {
        //                Title = "Service temporarily unavailable",
        //                Detail = "We are unable to validate products right now. Please try again later.",
        //                Status = StatusCodes.Status503ServiceUnavailable,
        //                Instance = HttpContext.Request.Path
        //            };
        //            Response.Headers["X-Trace-Id"] = traceId;
        //            return StatusCode(StatusCodes.Status503ServiceUnavailable, problem);
        //        }

        //        // default: generic problem (avoid leaking internal details)
        //        return Problem(orderResponseResult.ErrorMessage);
        //    }

        //    return Created($"/api/orders/{orderResponseResult.Data.OrderId}", orderResponseResult.Data);
        //}

        [HttpPut]
        public async Task<IActionResult> UpdateOrder(Guid orderId,OrderUpdateRequestDTO orderUpdateRequestDTO)
        {
            if(orderUpdateRequestDTO == null || orderId == Guid.Empty || orderId != orderUpdateRequestDTO.OrderId)
            {
                return BadRequest("parameters does not matched");
            }

            //check existing orders

            Result<OrderResponse> existingOrderResult = await _ordersService.GetOrderByCondition(Builders<OrderSumary>.Filter.Eq(order => order.OrderID, orderUpdateRequestDTO.OrderId));

            if (!existingOrderResult.Success)
            {
                return BadRequest(existingOrderResult.ErrorMessage);
            }

            //validate UserID

            //Validate ProductID

            //OrderResponse? orderResponse = await _ordersService.UpdateOrder(orderUpdateRequestDTO);
            Result<OrderResponse> orderResponseResult = await _ordersService.UpdateOrder(orderUpdateRequestDTO);
            if (!orderResponseResult.Success)
            {
                return Problem(orderResponseResult.ErrorMessage);
            }
            return Ok(orderResponseResult.Data);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteOrder(Guid orderID)
        {
            if (orderID == Guid.Empty)
            {
                return BadRequest("Parameter cannot be null");
            }

            //check order is existing s

            Result<OrderResponse> orderResponseResult = await _ordersService.DeleteOrder(orderID);
            if (!orderResponseResult.Success)
            {
                return Problem(orderResponseResult.ErrorMessage);
            }

            return Ok(orderResponseResult.Data);
        }

    }
}
