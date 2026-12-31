using System.ComponentModel.DataAnnotations;

namespace Demo.Web.Areas.Admin.Models
{
    public class CategoryFormModel
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Enter a name for this category.")]
        [StringLength(200, ErrorMessage = "Name cannot be longer than 200 characters.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Enter a slug for this category URL.")]
        [StringLength(200, ErrorMessage = "Slug cannot be longer than 200 characters.")]
        [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug can only contain lowercase letters, numbers, and dashes.")]
        public string Slug { get; set; }
        public string? Description { get; set; }
        public bool IsVisible { get; set; } = true;
        public IFormFile? Image { get; set; }
        public bool RemoveImage { get; set; }
        public string? ImagePath { get; set; }
        public int ProductsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
