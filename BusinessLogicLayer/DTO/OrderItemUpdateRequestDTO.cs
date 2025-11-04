using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersMicroservice.BussinessLogicLayer.DTO
{
    public class OrderItemUpdateRequestDTO
    {
        public Guid ProductID { get; set; }

        public decimal UnitPrice { get; set; }
        //public decimal TotalPrice { get; set; }
        public decimal Quantity { get; set; }
    }
}
