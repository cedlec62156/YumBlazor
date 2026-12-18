using YumBlazor.Data.ViewModels;

namespace YumBlazor.Repository.IRepository
{
    public interface IProductRepository
    {
        Task<Products> CreateAsync(Products product);
        Task<Products?> UpdateAsync(Products product);
        Task<bool> DeleteAsync(int id);
        Task<Products?> GetProductAsync(int id);
        Task<IEnumerable<Products>> GetAllProductsAsync();
    }
}
