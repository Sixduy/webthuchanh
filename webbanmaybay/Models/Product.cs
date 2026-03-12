using System.ComponentModel.DataAnnotations;

namespace webbanmaybay.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên máy bay không được để trống")]
        public string Name { get; set; } = string.Empty;

        [Range(1000000, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 1,000,000 USD")]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại máy bay")]
        public int CategoryId { get; set; }

        public string? ImageUrl { get; set; }
    }
}
