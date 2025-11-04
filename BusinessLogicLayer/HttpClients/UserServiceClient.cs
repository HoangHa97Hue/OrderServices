using BussinessLogicLayer.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using MongoDB.Driver;
using SharedProject.CustomExceptions;
using Microsoft.Extensions.Logging;

namespace BussinessLogicLayer.HttpClients
{
    public class UserServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<UserServiceClient> _logger;
        public UserServiceClient(HttpClient httpClient, ILogger<UserServiceClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }
        public async Task<UserDTO?> GetUserByUserID(Guid userID)
        {
            _logger.LogInformation("Calling User service for user {ProductId}", userID);
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/users/{userID}");

            //if (!response.IsSuccessStatusCode)
            //{
            //    return null;
            //}


            return response.StatusCode switch
            {
                HttpStatusCode.OK => await response.Content.ReadFromJsonAsync<UserDTO>(),
                HttpStatusCode.NotFound => throw new ProductNotFoundException($"User with ID {userID} not found"),
                HttpStatusCode.NotImplemented => throw new FallBackPoliciesUnavailableException("Fall back policies can not implemented"),
                HttpStatusCode.BadRequest => throw new ArgumentException("Invalid UserID format"),
                _ => throw new HttpRequestException($"User microservice returned unexpected status: {response.StatusCode}")

            };
        }
    }
}
