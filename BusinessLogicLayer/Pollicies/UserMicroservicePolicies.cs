using Microsoft.Extensions.Logging;
using Polly;
using Polly.CircuitBreaker;
using System;
using System.Net.Http;

namespace BussinessLogicLayer.Pollicies
{
    public class UserMicroservicePolicies : IUserMicroservicePolicies
    {
        private readonly ILogger<UserMicroservicePolicies> _logger;
        private readonly IAsyncPolicy<HttpResponseMessage> _circuitBreakerPolicy;

        public UserMicroservicePolicies(ILogger<UserMicroservicePolicies> logger)
        {
            _logger = logger;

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
