using YumBlazor.Data.ViewModels;

namespace YumBlazor.Repository.IRepository
{
    public interface ICategoryRepository
    {
        Task<Category> CreateAsync(Category obj);
        Task<Category> UpdateAsync(Category obj);
        Task<bool> DeleteAsync(int id);
        Task<Category?> GetCategoryAsync(int id);
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
    }
}
