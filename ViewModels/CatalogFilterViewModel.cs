namespace FurnitureStore.ViewModels
{
    public class CatalogFilterViewModel
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Material { get; set; }
        public string? Color { get; set; }
        public string? Style { get; set; }
        public string SortBy { get; set; } = "newest";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 9;
    }
}
