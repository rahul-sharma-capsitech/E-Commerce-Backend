namespace test_app.DTOs
{
    public class ProductQuery
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Filtering
        public string? Name { get; set; }
        public string? SubCategoryId { get; set; }
        public bool? IsActive { get; set; }
    }
}
