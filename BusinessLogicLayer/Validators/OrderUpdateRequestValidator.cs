using FluentValidation;
using OrdersMicroservice.BussinessLogicLayer.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersMicroservice.BussinessLogicLayer.Validators
{
    public class OrderUpdateRequestValidator : AbstractValidator<OrderUpdateRequestDTO>
    {
        public OrderUpdateRequestValidator()
        {
            RuleFor(temp => temp.OrderId).NotEmpty().WithErrorCode("OrderId can not be blank");
            RuleFor(temp => temp.UserId).NotEmpty().WithErrorCode("UserID can not be blank");
            RuleFor(temp => temp.OrderDate).NotEmpty().WithErrorCode("Order Date can not be blank");
            RuleFor(temp => temp.OrderItems).NotEmpty().WithErrorCode("Order Items can not be blank");
        }
    }
}
