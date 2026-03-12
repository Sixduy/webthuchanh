using webbanmaybay.Models;

namespace webbanmaybay.Repositories
{
    public interface ICategoryRepository
    {
        // Lấy toàn bộ danh sách hãng máy bay
        IEnumerable<Category> GetAllCategories();

        // Tìm hãng máy bay theo ID
        Category? GetCategoryById(int id);
    }
}
