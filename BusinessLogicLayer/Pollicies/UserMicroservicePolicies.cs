using Microsoft.Extensions.Logging;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogicLayer.Pollicies
{
    public class UserMicroservicePolicies : IUserMicroservicePolicies
    {
        private readonly ILogger<UserMicroservicePolicies> _logger;

        public UserMicroservicePolicies(ILogger<UserMicroservicePolicies> logger)
        {
            this._logger = logger;
        }
        public IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        {
            AsyncCircuitBreakerPolicy<HttpResponseMessage> policy = Policy.HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
                .CircuitBreakerAsync(
                   handledEventsAllowedBeforeBreaking: 3,
                   durationOfBreak: TimeSpan.FromSeconds(40),
                   onBreak: (outcome, timespan) =>
                   {
                       _logger.LogInformation($"Circuit breaker has opened for {timespan.TotalSeconds} seconds, the subsequent requests will be blocked.");
                   },
                   onReset: () =>
                   {
                       _logger.LogInformation($"Circuit breaker closed, the subsequent requests will be allowed");
                   }
                );

            return policy;

        }
    }
}
