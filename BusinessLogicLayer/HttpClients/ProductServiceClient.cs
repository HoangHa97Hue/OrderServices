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
    public class ProductServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProductServiceClient> _logger;
        public ProductServiceClient(HttpClient httpClient, ILogger<ProductServiceClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }
        public async Task<ProductDTO?> GetProductByProductID(Guid productID)
        {
            _logger.LogInformation("Calling product service for product {ProductId}", productID);
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/products/product-id/{productID}");

            //if (!response.IsSuccessStatusCode)
            //{
            //    return null;
            //}


            return response.StatusCode switch
            {
                HttpStatusCode.OK => await response.Content.ReadFromJsonAsync<ProductDTO>(),
                HttpStatusCode.NotFound => throw new ProductNotFoundException($"Product with ID {productID} not found"),
                HttpStatusCode.NotImplemented => throw new FallBackPoliciesUnavailableException("Fall back policies can not implemented"),
                HttpStatusCode.BadRequest => throw new ArgumentException("Invalid productID format"),
                _ => throw new HttpRequestException($"Product service returned unexpected status: {response.StatusCode}")

            };
        }
    }
}
