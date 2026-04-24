namespace test_app.DTOs
{
    public class SubCategoryQuery
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Filtering
        public string? Name { get; set; }
        public string? CategoryId { get; set; }
        public bool? IsActive { get; set; }
    }
}
