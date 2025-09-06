using Microsoft.EntityFrameworkCore;
using WpfEfApp.Data;
using WpfEfApp.Models;

namespace WpfEfApp.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context) => _context = context;

        public async Task<List<Product>> GetAsync(string search = null)
        {
            var q = _context.Products
                            .AsNoTracking()
                            .Include(p => p.Category)
                            .AsQueryable();
            if (!string.IsNullOrEmpty(search))
                q = q.Where(p => p.Name.Contains(search) || p.Category.Name.Contains(search));
            return await q.OrderBy(p => p.Name).ToListAsync();
        }
        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products.Include(p => p.Category)
                                          .FirstOrDefaultAsync(p => p.ProductId == id);
        }



        public async Task AddAsync(Product product)
        {
            using var context = new AppDbContext();
            context.Products.Add(product);
            await context.SaveChangesAsync();
            _context.ChangeTracker.Clear();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}