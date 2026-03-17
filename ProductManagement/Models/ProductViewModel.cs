using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProductManagement.Models
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }

        public string? ProductName { get; set; }

        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        // dùng cho dropdown Category
        public List<SelectListItem>? Categories { get; set; }
    }
}