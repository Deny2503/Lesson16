using AutoMapper;
using Lesson16.DTOs;
using Lesson16.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lesson16.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMapper _mapper;

        public OrdersController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        public ActionResult<IEnumerable<OrderDto>> GetOrders()
        {
            var orders = new List<Order>
            {
                new Order
                {
                    OrderId = 1001,
                    User = new User { Name = "Alice" },
                    Items = new List<OrderItem>
                    {
                        new OrderItem { ProductName = "Laptop", Quantity = 2 },
                        new OrderItem { ProductName = "Mouse", Quantity = 1 }
                    }
                },
                new Order
                {
                    OrderId = 1002,
                    User = new User { Name = "Bob" },
                    Items = new List<OrderItem>
                    {
                        new OrderItem { ProductName = "Keyboard", Quantity = 3 }
                    }
                }
            };

            var dtos = _mapper.Map<List<OrderDto>>(orders);
            return Ok(dtos);
        }
    }
}
