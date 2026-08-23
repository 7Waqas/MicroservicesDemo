using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Repositories;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;

        public OrderController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderReadDto>>> GetAll()
        {
            var orders = await _orderRepository.GetAllAsync();
            var results = orders.Select(o => new OrderReadDto
            {
                Id = o.Id,
                productName = o.productName,
                Quatity = o.Quatity,
                TotalPrice = o.TotalPrice,
                OrderTime = o.OrderTime
            }).ToList();
            return Ok(results);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderReadDto>> GetById(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order is null) return NotFound();
            return Ok(new OrderReadDto
            {
                Id = order.Id,
                productName = order.productName,
                Quatity = order.Quatity,
                TotalPrice = order.TotalPrice,
                OrderTime = order.OrderTime
            });
        }

        [HttpPost]
        public async Task<ActionResult<OrderReadDto>> Create(OrderCreateDto dto)
        {
            var order = new Order
            {
                productName = dto.productName,
                Quatity = dto.Quatity,
                TotalPrice = dto.TotalPrice
            };

            var created = await _orderRepository.AddAsync(order);

            var readDto = new OrderReadDto
            {
                Id = created.Id,
                productName = created.productName,
                Quatity = created.Quatity,
                TotalPrice = created.TotalPrice,
                OrderTime = created.OrderTime
            };

            return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderReadDto>> Update(int id,OrderUpdateDto dto)
        {
            var order = new Order
            {
                Id = id,
                productName = dto.productName,
                Quatity = dto.Quatity,
                TotalPrice = dto.TotalPrice
            };
            var sucess = await _orderRepository.UpdateAsync(order);
            if (!sucess) return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<OrderReadDto>> Delete(int id)
        {
            var sucess = await _orderRepository.DeleteAsync(id);
            if (!sucess) return NotFound();

            return Ok(new OrderDeleteDto { Id = id, isDeleted = true});
        }
    }
}
