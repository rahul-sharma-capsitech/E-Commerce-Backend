namespace test_app.Common
{
    public class PagedResponse<T>
    {
        public bool Status { get; set; }
        public string Message { get; set; } = "";
        public T Result { get; set; } = default!;

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
    }

    public class ApiResponse<T>
    {
        public bool Status { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public T? Result { get; set; }
    }
}
