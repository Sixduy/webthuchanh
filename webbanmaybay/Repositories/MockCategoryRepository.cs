using webbanmaybay.Models;

namespace webbanmaybay.Repositories
{
    public class MockCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categories;

        public MockCategoryRepository()
        {
            // Khởi tạo dữ liệu mẫu cho các dòng máy bay
            _categories = new List<Category>
            {
                new Category { Id = 1, Name = "Boeing Commercial" },
                new Category { Id = 2, Name = "Airbus Series" },
                new Category { Id = 3, Name = "Private Luxury Jets" },
                new Category { Id = 4, Name = "Military Aircraft" }
            };
        }

        // Trả về toàn bộ danh sách hãng
        public IEnumerable<Category> GetAllCategories()
        {
            return _categories;
        }

        // Tìm kiếm hãng cụ thể
        public Category? GetCategoryById(int id)
        {
            return _categories.FirstOrDefault(c => c.Id == id);
        }
    }
}
