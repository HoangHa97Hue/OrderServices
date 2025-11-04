using FluentValidation;
using OrdersMicroservice.BussinessLogicLayer.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersMicroservice.BussinessLogicLayer.Validators
{
    public class OrderAddRequestValidator : AbstractValidator<OrderAddRequestDTO>
    {
        public OrderAddRequestValidator()
        {
            RuleFor(temp => temp.UserId).NotEmpty().WithErrorCode("UserID can not be blank");
            RuleFor(temp => temp.OrderDate).NotEmpty().WithErrorCode("Order Date can not be blank");
            RuleFor(temp => temp.OrderItems).NotEmpty().WithErrorCode("Order Items can not be blank");
        }
    }
}
