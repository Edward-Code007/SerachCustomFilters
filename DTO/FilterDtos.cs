public record FilteredProducts(string uuid, string ProductName, string[] CategoryName, double Price);

public record FilterFields(
    string? productBrand,
    int? minPrice,
    int? maxPrice,
    string? catName,
    int pageNumber = 1,
    int pageSize = 3)
{
    public int pageNumber { get; init; } = pageNumber < 1 ? 1 : pageNumber;
    public int pageSize { get; init; } = pageSize < 3 ? 3 : (pageSize > 20 ? 20 : pageSize);
}
