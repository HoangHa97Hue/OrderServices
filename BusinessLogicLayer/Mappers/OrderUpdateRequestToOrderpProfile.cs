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
    public class OrderUpdateRequestToOrderpProfile : Profile
    {
        public OrderUpdateRequestToOrderpProfile()
        {
            CreateMap<OrderUpdateRequestDTO, OrderSumary>()
                .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.OrderID, opt => opt.MapFrom(src => src.OrderId))
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.OrderDate))
                .ForMember(dest => dest.TotalBill, opt => opt.Ignore())
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.OrderItems))
                .ForMember(dest => dest._id, opt => opt.Ignore());
        }
    }
}
