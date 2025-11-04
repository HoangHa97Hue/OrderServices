using Microsoft.OpenApi.Models;
using OrdersMicroservices.BusinessLogicLayer;
using OrdersMicroservices.DataAccessLayer;
using Serilog;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddBussinessLogicLayerServices(builder.Configuration);
builder.Services.AddDataAccessLayerServices(builder.Configuration);
builder.Host.UseSerilog((context, configuration) => 
                        configuration.ReadFrom.Configuration(context.Configuration));
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "OrderServices", Version = "v1" });

    // Enable để xem lỗi chi tiết
    c.DescribeAllParametersInCamelCase();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
