using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using test_app.Common;
using test_app.DTOs;
using test_app.Models;
using test_app.Services;

namespace test_app.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubCategoryController : ControllerBase
    {
        private readonly SubCategoryService _subCategoryService;
        private readonly CategoryService _categoryService;

        public SubCategoryController(SubCategoryService subCategoryService, CategoryService categoryService)
        {
            _subCategoryService = subCategoryService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<PagedResponse<List<SubCategoryDto>>> Get([FromQuery] SubCategoryQuery query)
        {
            var res = new PagedResponse<List<SubCategoryDto>>();

            var subCategories = await _subCategoryService.GetAsync();

            if (subCategories == null || !subCategories.Any())
            {
                res.Status = false;
                res.Message = "No Sub Categories found";
                res.Result = new List<SubCategoryDto>();
                return res;
            }

            // ✅ Filtering
            if (!string.IsNullOrEmpty(query.Name))
            {
                subCategories = subCategories
                    .Where(x => x.Name.ToLower().Contains(query.Name.ToLower()))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(query.CategoryId))
            {
                subCategories = subCategories
                    .Where(x => x.CategoryId == query.CategoryId)
                    .ToList();
            }

            if (query.IsActive.HasValue)
            {
                subCategories = subCategories
                    .Where(x => x.IsActive == query.IsActive.Value)
                    .ToList();
            }

            // ✅ Total count BEFORE pagination
            var totalRecords = subCategories.Count;

            // ✅ Pagination
            var pagedData = subCategories
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            // ✅ Category mapping (optimized)
            var categories = await _categoryService.GetAsync() ?? new List<Category>();
            var categoryDict = categories.ToDictionary(x => x.Id);

            var result = pagedData.Select(subCategory =>
            {
                categoryDict.TryGetValue(subCategory.CategoryId ?? "", out var category);

                return new SubCategoryDto
                {
                    Id = subCategory.Id!,
                    CategoryId = subCategory.CategoryId,
                    Name = subCategory.Name,
                    Slug = subCategory.Slug,
                    DisplayOrder = subCategory.DisplayOrder,
                    IsActive = subCategory.IsActive,
                    CreatedAt = subCategory.CreatedAt,
                    CategoryName = category?.Name,
                    CategorySlug = category?.Slug
                };
            }).ToList();

            // ✅ Response
            res.Status = true;
            res.Message = "SubCategories fetched successfully";
            res.Result = result;
            res.PageNumber = query.PageNumber;
            res.PageSize = query.PageSize;
            res.TotalRecords = totalRecords;

            return res;
        }

        [HttpPost]
        public async Task<ApiResponse<SubCategory>> Create(CreateSubCategoryDto dto)
        {
            ApiResponse<SubCategory> res = new();

            var sub_category = new SubCategory
            {
                CategoryId = dto.CategoryId,
                Name = dto.Name,
                Slug = dto.Slug,
                DisplayOrder = dto.DisplayOrder,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _subCategoryService.CreateAsync(sub_category);
            res.Status = true;
            res.Message = "sub category Created successfully";
            res.Result = sub_category;
            return res;
        }
    }
}
