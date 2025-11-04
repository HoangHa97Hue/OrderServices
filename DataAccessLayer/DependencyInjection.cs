using DataAccessLayer.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;
using MongoDB.Driver;
using OrdersMicroservice.DataAccessLayer.Repositories;

namespace OrdersMicroservices.DataAccessLayer
{
    public static class DependencyInjection
    {
        /// <summary>
        ///  Add Data access layer Services  
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        //public static IServiceCollection  AddDataAccessLayerServices(this IServiceCollection services, IConfiguration configuration)
        public static IServiceCollection  AddDataAccessLayerServices(this IServiceCollection services, IConfiguration configuration)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.String));
            string connection = configuration.GetConnectionString("MongoDB")!;
            connection = connection.Replace("$MONGO_HOST", Environment.GetEnvironmentVariable("MONGO_HOST"))
                .Replace("$MONGO_PORT", Environment.GetEnvironmentVariable("MONGO_PORT"));
            services.AddSingleton<IMongoClient>(new MongoClient(connection));
            services.AddScoped<IMongoDatabase>(provider =>
            {
                IMongoClient client = provider.GetRequiredService<IMongoClient>();
                return client.GetDatabase("OrdersDatabase");
            });

            services.AddScoped<IOrderRepository, OrderRepository>();

            return services;
        }
    }
}
