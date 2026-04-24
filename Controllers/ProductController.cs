using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using test_app.Common;
using test_app.DTOs;
using test_app.Models;
using test_app.Services;

namespace test_app.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly UserService _userService;

        public ProductController(ProductService productService, UserService userService)
        {
            _productService = productService;
            _userService = userService;
        }

        [HttpGet]
        public async Task<PagedResponse<List<ProductWithUserDto>>> Get([FromQuery] ProductQuery query)
        {
            var res = new PagedResponse<List<ProductWithUserDto>>();
            var products = await _productService.GetAsync();

            if(products == null || !products.Any())
            {
                res.Status = false;
                res.Message = "No Product found.";
                res.Result = new List<ProductWithUserDto>();
                return res;
            }

            // ✅ Filtering
            if (!string.IsNullOrEmpty(query.Name))
            {
                products = products
                    .Where(x => x.Name.ToLower().Contains(query.Name.ToLower()))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(query.SubCategoryId))
            {
                products = products
                    .Where(x => x.SubCategoryId == query.SubCategoryId)
                    .ToList();
            }

            if (query.IsActive.HasValue)
            {
                products = products
                    .Where(x => x.IsActive == query.IsActive.Value)
                    .ToList();
            }

            // ✅ Total count BEFORE pagination
            var totalRecords = products.Count;

            // ✅ Pagination
            var pagedData = products
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            if (products == null || !products.Any())
            {
                res.Status = false;
                res.Message = "No products found";
                res.Result = new List<ProductWithUserDto>();
                return res;
            }

            var result = new List<ProductWithUserDto>();

            foreach (var product in products)
            {
                var dto = new ProductWithUserDto
                {
                    Id = product.Id!,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = product.Quantity,
                    UserId = product.UserId
                };

                if (!string.IsNullOrEmpty(product.UserId))
                {
                    var user = await _userService.GetByIdAsync(product.UserId);

                    if (user != null)
                    {
                        dto.UserName = user.Name;
                        dto.Email = user.Email;
                    }
                }

                result.Add(dto);
            }

            res.Status = true;
            res.Message = "Products fetched successfully";
            res.Result = result;
            res.PageNumber = query.PageNumber;
            res.PageSize = query.PageSize;
            res.TotalRecords = totalRecords;

            return res;
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<ApiResponse<Product>> Get(string id)
        {
            ApiResponse<Product> res = new();

            var product = await _productService.GetAsync(id);

            if (product == null)
            {
                res.Status = false;
                res.Message = "Product not found";
                res.Result = null;
            }
            else
            {
                res.Status = true;
                res.Message = "Product fetched successfully";
                res.Result = product;
            }

            return res;
        }

        // ✅ CREATE
        [HttpPost]
        public async Task<ApiResponse<Product>> Create(CreateProductDto dto)
        {
            ApiResponse<Product> res = new();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Quantity = dto.Quantity,
                UserId = userId!,
                SubCategoryId = dto.SubCategoryId,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _productService.CreateAsync(product);

            res.Status = true;
            res.Message = "Product Created successfully";
            res.Result = product;

            return res;
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public async Task<ApiResponse<Product>> Update(string id, UpdateProductDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return new ApiResponse<Product>
                {
                    Status = false,
                    Message = "Unauthorized"
                };
            }

            var existing = await _productService.GetAsync(id);
            if (existing == null)
            {
                return new ApiResponse<Product>
                {
                    Status = false,
                    Message = "Product Not Found."
                };
            }

            existing.Name = dto.Name;
            existing.Price = dto.Price;
            existing.Quantity = dto.Quantity;
            existing.UserId = userId!;
            existing.SubCategoryId = dto.SubCategoryId;
            existing.IsActive = dto.IsActive;
            existing.UpdatedAt = DateTime.UtcNow;

            var success = await _productService.UpdateAsync(id, userId!, existing);

            if (!success)
            {
                return new ApiResponse<Product>
                {
                    Status = false,
                    Message = "Not allowed"
                };
            }

            return new ApiResponse<Product>
            {
                Status = true,
                Message = "Updated successfully",
                Result = existing
            };
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<ApiResponse<Product>> Delete(string id)
        {
            ApiResponse<Product> res = new();
            var existing = await _productService.GetAsync(id);
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                res.Status = false;
                res.Message = "Unauthorized";
            }

            if (existing == null)
            {
                res.Status = false;
                res.Message = "Product Not Found";
            }

            await _productService.RemoveAsync(id, userId!);
            res.Status = false;
            res.Message = "Product Deleted Successfully.";
            return res;
        }

        [HttpGet("my-products")]
        public async Task<ApiResponse<List<Product>>> GetMyProducts()
        {
            ApiResponse<List<Product>> res = new();
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                res.Status = false;
                res.Message = "Unauthorized";
            }
            var products = await _productService.GetByUserIdAsync(userId!);

            if (products == null || !products.Any())
            {
                res.Status = false;
                res.Message = "No products found";
                res.Result = [];
            }
            else
            {
                res.Status = true;
                res.Message = "Products fetched successfully";
                res.Result = products;
            }

            return res;
        }
    }
}
