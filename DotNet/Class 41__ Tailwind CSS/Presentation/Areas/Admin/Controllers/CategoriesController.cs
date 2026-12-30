using Cortex.Mediator;
using Application.Features.CategoryManagement;
using Application.Features.ProductManagement.Queries;
using Application.Features.CategoryManagement.Commands;
using Domain.Entities;
using Demo.Web.Areas.Admin.Models;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Demo.Application.Features.CategoryManagement.Queries;

namespace Demo.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private ILogger<CategoriesController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CategoriesController(IWebHostEnvironment webHostEnvironment,
            IMediator mediator, ILogger<CategoriesController> logger, IMapper mapper)
        {
            _webHostEnvironment = webHostEnvironment;
            _mediator = mediator;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories(int pageIndex, int pageSize, string? q = null, string? visibility = null, 
            List<TabulatorSorter>? sorters = null)
        {
            try
            {
                if (pageIndex < 1)
                    pageIndex = 1;

                if(pageSize != 10 && pageSize != 25 && pageSize != 50 && pageSize != 100)
                    pageSize = 20;

                bool? isVisible = visibility == "visible" ? true 
                    : visibility == "hidden" ? false 
                    : null;

                var sort = sorters?.FirstOrDefault();

                var query = new GetAllCategoriesByPagingSPQuery
                {
                    Name = string.IsNullOrWhiteSpace(q) ? null : q.Trim(),
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                    IsVisible = isVisible,
                    SortText = GetSortText(sort?.Field, sort?.Dir)
                };

                var (categories, total, totalDisplay, visibleCount, productsTotal) = 
                    await _mediator.SendQueryAsync(query);

                var rows = categories.Select(c => new
                {
                    id = c.Id,
                    name = c.Name,
                    slug = c.Slug,
                    products = c.Products,
                    status = c.IsVisible ? "visible" : "hidden",
                    updated = GetRelativeTime(c.UpdatedAt),
                    UpdatedAgo = GetMinutesAgo(c.UpdatedAt),
                }).ToList();

                var lastPage = Math.Max(1, (int)Math.Ceiling((double)totalDisplay / pageSize));

                return Json(new
                {
                    data = rows,
                    last_page = lastPage,
                    last_row = totalDisplay,
                    stats = new
                    {
                        total = total,
                        visible = visibleCount,
                        products = productsTotal,
                        hidden = total - visibleCount

                    }
                });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching categories");
                return Json(new
                {
                    data = Array.Empty<object>(),
                    last_page = 1,
                    last_row = 0,
                    stats = new
                    {
                        total = 0,
                        visible = 0,
                        products = 0,
                        hidden = 0
                    },
                    error = "An error occurred while fetching categories. Please try again."

                });
            }
        }

        private static int GetMinutesAgo(DateTime dateTime)
        {
            var minutes = (int)(DateTime.UtcNow - dateTime).TotalMinutes;
            return minutes < 0 ? 0 : minutes;
        }

        private static string GetRelativeTime(DateTime dateTime)
        {
            var minutes = GetMinutesAgo(dateTime);

            if(minutes < 1) return "Just now";
            if(minutes < 60) return $"{minutes} minute{(minutes > 1 ? "s" : "")} ago";

            var hours = minutes / 60;
            if(hours < 24) return $"{hours} hour{(hours > 1 ? "s" : "")} ago";

            var days = hours / 24;
            return $"{days} day{(days > 1 ? "s" : "")} ago";
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CategoryFormModel { IsVisible = true });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryFormModel model)
        {
            string? uploadedImagePath = null;

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                uploadedImagePath = await SaveImageAsync(model.Image);

                var category = _mapper.Map<Category>(model);
                category.Id = Guid.NewGuid();
                category.ImagePath = uploadedImagePath;
                category.CreatedAt = DateTime.UtcNow;
                category.UpdatedAt = DateTime.UtcNow;

                await _mediator.SendCommandAsync(
                    new CategoryAddCommand{ Category = category });

                TempData["Success"] = "Category created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch(InvalidOperationException ex)
            {
                DeleteImageFile(uploadedImagePath);
                _logger.LogError(ex, "Error creating category");
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch(DbUpdateException ex)
            {
                DeleteImageFile(uploadedImagePath);
                _logger.LogError(ex, "Database update error creating category");
                ModelState.AddModelError(string.Empty, "An error occurred while saving the category. Please try again.");
                return View(model);
            }
            catch (Exception ex)
            {
                DeleteImageFile(uploadedImagePath);
                _logger.LogError(ex, "Unexpected error creating category");
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again.");
                return View(model);
            }
        }

        private void DeleteImageFile(string? uploadedImagePath)
        {
            if(string.IsNullOrWhiteSpace(uploadedImagePath))
                return;

            try
            {
                var relativePath = uploadedImagePath.TrimStart('/')
                    .Replace('/', Path.DirectorySeparatorChar);

                var fullPath = Path.Combine(GetWebRootPath(), relativePath);

                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image file");  
            }
        }
        private static string GetSortText(string? field, string? dir)
        {
            var direction = string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase) ? "desc" : "asc";

            return field switch
            {
                "products" => $"Products {direction}",
                "status" => direction == "asc" ? "IsVisible desc" : "IsVisible asc",
                "updated" or "updatedAgo" => $"UpdatedAt {direction}",
                _ => $"Name {direction}"
            };
        }

        public IActionResult Edit(int id)
        {
            return View();
        }

        private async Task<string?> SaveImageAsync(IFormFile? image)
        {
            if (image == null || image.Length == 0)
            {
                return null;
            }

            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

            if(extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                throw new Exception("Only JPG and PNG images are allowed.");
            }

            if(image.Length > 2 * 1024 * 1024)
            {
                throw new Exception("Image size cannot exceed 2MB.");
            }

            var uploadsFolder = Path.Combine(GetWebRootPath(), "uploads", "categories");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }
            return "/uploads/categories/" + uniqueFileName;
        }

        private string GetWebRootPath()
        {
            return _webHostEnvironment.WebRootPath ??
                Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
        }
    }
}
