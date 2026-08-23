using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _context;

        public OrderRepository(OrderDbContext context)
        {
            _context = context;
        }
        public async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders.ToListAsync();
        }
        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders.FindAsync(id);
        }
        public async Task<Order> AddAsync(Order order)
        {
            _context.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<bool> UpdateAsync(Order order)
        {
            var existing = await _context.Orders.FindAsync(order.Id);
            if (existing is null) return false;
            existing.productName = order.productName;
            existing.Quatity = order.Quatity;
            existing.TotalPrice = order.TotalPrice;

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Orders.FindAsync(id);
            if (existing is null) return false;
            _context.Orders.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }


    }
}
