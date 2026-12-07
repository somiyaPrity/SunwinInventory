using Microsoft.EntityFrameworkCore;
using SunwinInventory.Data;
using SunwinInventory.Models;
using SunwinInventory.Repositories.Interfaces;

namespace SunwinInventory.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly SunwinInventoryContext _context;

        public CustomerRepository(SunwinInventoryContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .OrderBy(x => x.CustomerName)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task CreateAsync(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<Customer?> GetLastCustomerAsync()
        {
            return await _context.Customers
                .OrderByDescending(x => x.CustomerId)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> HasTransactionsAsync(int id)
        {
            return await _context.SalesInvoices
                       .AnyAsync(x => x.CustomerId == id) ||
                   await _context.CustomerPayments
                       .AnyAsync(x => x.CustomerId == id);
        }
    }
}