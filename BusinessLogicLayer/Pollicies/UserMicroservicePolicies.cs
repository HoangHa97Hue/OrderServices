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
using Microsoft.Extensions.Logging;
using Polly;
using Polly.CircuitBreaker;
using System;
using System.Net.Http;
using Microsoft.AspNetCore.Http;

namespace OrderServices.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersService _ordersService;
        private readonly ILogger<OrdersController> _logger;
        private readonly IAsyncPolicy<HttpResponseMessage> _circuitBreakerPolicy;

        public OrdersController(IOrdersService ordersService, ILogger<OrdersController> logger)
        {
            this._ordersService = ordersService;
            this._logger = logger;

            // Create a single circuit-breaker instance and reuse it so its state is preserved
            _circuitBreakerPolicy = Policy<HttpResponseMessage>
                .Handle<HttpRequestException>()                 // handle network / request exceptions
                .OrResult(r => !r.IsSuccessStatusCode)          // handle non-success HTTP responses (4xx/5xx)
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 3,
                    durationOfBreak: TimeSpan.FromSeconds(100),
                    onBreak: (outcome, timespan) =>
                    {
                        if (outcome.Exception != null)
                        {
                            _logger.LogInformation(outcome.Exception, "Circuit breaker opened due to exception. Blocking for {Seconds} seconds.", timespan.TotalSeconds);
                        }
                        else
                        {
                            _logger.LogInformation("Circuit breaker opened due to HTTP {StatusCode}. Blocking for {Seconds} seconds.", outcome.Result?.StatusCode, timespan.TotalSeconds);
                        }
                    },
                    onReset: () =>
                    {
                        _logger.LogInformation("Circuit breaker closed, subsequent requests will be allowed");
                    },
                    onHalfOpen: () =>
                    {
                        _logger.LogInformation("Circuit breaker is half-open, allowing a trial request");
                    }
                );
        }

        public IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        {
            return _circuitBreakerPolicy;
        }
    }
}
