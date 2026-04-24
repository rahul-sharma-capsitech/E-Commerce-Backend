using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using test_app.Common;
using test_app.Models;
using test_app.Services;

namespace test_app.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public CategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ApiResponse<List<CategoryDto>>> Get()
        {
            var res = new ApiResponse<List<CategoryDto>>();
            var categories = await _categoryService.GetAsync();
            if (categories == null || !categories.Any())
            {
                res.Status = false;
                res.Message = "No categories found";
                res.Result = new List<CategoryDto>();
                return res;
            }
            var result = new List<CategoryDto>();
            foreach (var category in categories)
            {
                var dto = new CategoryDto
                {
                    Id = category.Id!,
                    Name = category.Name,
                    Slug = category.Slug,
                    Description = category.Description,
                };
                result.Add(dto);
            }
            res.Status = true;
            res.Message = "Categories fetched successfully";
            res.Result = result;
            return res;
        }

        // ✅ CREATE
        [HttpPost]
        public async Task<ApiResponse<Category>> Create(CreateCategoryDto dto)
        {
            ApiResponse<Category> res = new();

            var category = new Category
            {
                Name = dto.Name,
                Slug = dto.Slug,
                Description = dto.Description,
                DisplayOrder = dto.DisplayOrder,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _categoryService.CreateAsync(category);
            res.Status = true;
            res.Message = "Category Created successfully";
            res.Result = category;
            return res;
        }

        // Update
        [HttpPatch("{id}")]
        public async Task<ApiResponse<Category>> Update(string id, UpdateCategoryDto dto)
        {
            ApiResponse<Category> res = new();
            var existing = await _categoryService.GetAsync(id);
            if(existing == null)
            {
                res.Status = false;
                res.Message = "Category not found";
                return res;
            }

            if (dto.Name !=null)
                existing.Name = dto.Name;
            if(dto.Slug !=null)
                existing.Slug = dto.Slug;
            if(dto.Description !=null)
                existing.Description = dto.Description;
            if (dto.DisplayOrder.HasValue)
                existing.DisplayOrder = dto.DisplayOrder.Value;
            if (dto.IsActive.HasValue)
                existing.IsActive = dto.IsActive.Value;

            var success = await _categoryService.UpdateAsync(id, existing);

            if (!success)
            {
                res.Status = false;
                res.Message = "Category not updated.";
                return res;
            }

            res.Status = true;
            res.Message = "Category Updated Successfully.";
            res.Result = existing;
            return res;
        }

        // Delete
        [HttpDelete("{id}")]
        public async Task<ApiResponse<Category>> Delete(string id)
        {
            ApiResponse<Category> res = new();
            var existing = await _categoryService.GetAsync(id);
            
            if(existing == null)
            {
                res.Status = false;
                res.Message = "Category not found";
                return res;
            }

            await _categoryService.RemoveAsync(id);
            res.Status = true;
            res.Message = "Category Deleted Successfully.";
            return res;
        }
    }
}
