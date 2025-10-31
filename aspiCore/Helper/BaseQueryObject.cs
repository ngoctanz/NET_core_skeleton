namespace aspiCore.Helper
{
    public abstract class BaseQueryObject
    {
        // Sorting
        public string? SortBy { get; set; }
        public bool IsDescending { get; set; } = true;
        
        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}