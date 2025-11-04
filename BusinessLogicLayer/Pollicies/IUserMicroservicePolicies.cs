using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogicLayer.Pollicies
{
    public interface IUserMicroservicePolicies
    {
        IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy();
    }
}
