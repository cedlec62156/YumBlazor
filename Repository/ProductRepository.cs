using Microsoft.EntityFrameworkCore;
using YumBlazor.Data;
using YumBlazor.Data.ViewModels;
using YumBlazor.Repository.IRepository;

namespace YumBlazor.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _db;

        public ProductRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Products> CreateAsync(Products product)
        {
            _db.Product.Add(product);
            await _db.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _db.Product.FindAsync(id);
            if (product is null)
            {
                return false;
            }

            _db.Product.Remove(product);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Products>> GetAllProductsAsync()
        {
            return await _db.Product
                .AsNoTracking()
                .Include(product => product.Category)
                .OrderBy(product => product.Name)
                .ToListAsync();
        }

        public async Task<Products?> GetProductAsync(int id)
        {
            return await _db.Product
                .AsNoTracking()
                .Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.Id == id);
        }

        public async Task<Products?> UpdateAsync(Products product)
        {
            var productFromDb = await _db.Product.FirstOrDefaultAsync(existing => existing.Id == product.Id);
            if (productFromDb is null)
            {
                return null;
            }

            productFromDb.Name = product.Name;
            productFromDb.Price = product.Price;
            productFromDb.Description = product.Description;
            productFromDb.SpecialTag = product.SpecialTag;
            productFromDb.CategoryId = product.CategoryId;
            productFromDb.ImageUrl = product.ImageUrl;

            await _db.SaveChangesAsync();
            return productFromDb;
        }
    }
}
