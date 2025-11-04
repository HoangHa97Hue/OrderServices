using FluentValidation;
using OrdersMicroservice.BussinessLogicLayer.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogicLayer.Validators
{
    public class OrderItemUpdateRequestValidator : AbstractValidator<OrderItemUpdateRequestDTO>
    {
        public OrderItemUpdateRequestValidator()
        {
            RuleFor(temp => temp.ProductID).NotEmpty().WithErrorCode("ProductID can not be blank");
            RuleFor(temp => temp.UnitPrice).NotEmpty().WithErrorCode("UnitPrice can not be blank");
            RuleFor(temp => temp.Quantity).NotEmpty().WithErrorCode("Quantity can not be blank");
        }
    }
}
