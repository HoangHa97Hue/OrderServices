
using AutoMapper;
using BussinessLogicLayer.HttpClients;
using BussinessLogicLayer.Mappers;
using BussinessLogicLayer.Pollicies;
using BussinessLogicLayer.ServiceContracts;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrdersMicroservice.BusinessLogicLayer.ServiceContracts;
using OrdersMicroservice.BussinessLogicLayer.Validators;

namespace OrdersMicroservices.BusinessLogicLayer;
    public static class DependencyInjection
    {
        /// <summary>
        /// Add BussinessLogicLayer Services
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddBussinessLogicLayerServices(this IServiceCollection services, IConfiguration configuration)
        {
        //    services.AddValidatorsFromAssemblyContaining<OrderAddRequestValidator>();
        //    //services.AddAutoMapper((typeof(OrderUpdateRequestToOrderpProfile).Assembly);
        //    services.AddAutoMapper(typeof(OrderUpdateRequestToOrderpProfile).Assembly);
        //    services.AddScoped<IOrdersService, OrdersService>();
        ////services.AddHttpClient<ProductServiceClient>(client => client.BaseAddress = new Uri($"http://{configuration["ProductMicroServiceName"]}:" +
        ////    $" {configuration["ProductMicroServicePort"]}"));
        ////services.AddHttpClient<ProductServiceClient>(client => client.BaseAddress = new Uri($"http://{configuration["ProductMicroServiceName"]}:8080"));
        ////services.AddHttpClient<ProductServiceClient>(client => client.BaseAddress = new Uri($"http://{configuration["ProductMicroServiceName"]}:8080"));
        //services.AddHttpClient<ProductServiceClient>(client =>
        //    { client.BaseAddress = new Uri($"http://productmicroservice:8080"); })
        //    .AddPolicyHandler(
        //        services.BuildServiceProvider().GetRequiredService<IUserMicroservicePolicies>().GetCircuitBreakerPolicy()
        //    );

        //services.AddHttpClient<UserServiceClient>();

        services.AddValidatorsFromAssemblyContaining<OrderAddRequestValidator>();
        //services.AddAutoMapper((typeof(OrderUpdateRequestToOrderpProfile).Assembly);
        services.AddAutoMapper(typeof(OrderUpdateRequestToOrderpProfile).Assembly);
        services.AddScoped<IOrdersService, OrdersService>();

        services.AddScoped<IUserMicroservicePolicies, UserMicroservicePolicies>();

        services.AddHttpClient<ProductServiceClient>(client =>
        {
            client.BaseAddress = new Uri("http://productmicroservice:8080");
        })
        .AddPolicyHandler((serviceProvider, request) =>
        {
            var policyProvider = serviceProvider.GetRequiredService<IUserMicroservicePolicies>();
            return policyProvider.GetCircuitBreakerPolicy();
        });
        return services;
        }

    }
