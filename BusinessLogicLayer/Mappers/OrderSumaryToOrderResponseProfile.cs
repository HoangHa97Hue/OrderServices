using AutoMapper;
using OrdersMicroservice.BussinessLogicLayer.DTO;
using OrdersMicroservice.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogicLayer.Mappers
{
    public class OrderSumaryToOrderResponseProfile : Profile
    {
        public OrderSumaryToOrderResponseProfile()
        {
            CreateMap<OrderSumary, OrderResponse>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserID))
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderID))
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.OrderDate))
                .ForMember(dest => dest.TotalBill, opt => opt.MapFrom(src => src.TotalBill))
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.OrderItems));
        }
    }
}
