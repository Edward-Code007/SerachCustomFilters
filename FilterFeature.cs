using Microsoft.EntityFrameworkCore;
using SearchEngine;

public class FilterFeature
{
  private AppDbContext context { get; init; }

  public FilterFeature(AppDbContext context)
  {
    this.context = context;
  }

  public List<FilteredProducts> Filter(FilterFields filterFields)
  {
    var products = this.context.Products
        .Include(p => p.Categories)
        .AsQueryable();
    FilterBuilder filterBuilder = new(products, filterFields);
    return filterBuilder.Result().ToList();
  }

  private class FilterBuilder(IQueryable<Products> products, FilterFields filterFields)
  {
    private IQueryable<Products> lProducts = products;
    private FilterFields filterFields = filterFields;
    private void ApplyBrandFilter()
    {
      if (!string.IsNullOrWhiteSpace(this.filterFields.productBrand))
      {
        this.lProducts = this.lProducts.Where(x => x.Brand == this.filterFields.productBrand);
      }
    }
    private void ApplyPriceFilter()
    {
      if (this.filterFields.minPrice.HasValue)
      {
        this.lProducts = this.lProducts.Where(p => p.Price >= this.filterFields.minPrice);
      }
      if (this.filterFields.maxPrice.HasValue)
      {
        this.lProducts = this.lProducts.Where(p => p.Price <= this.filterFields.maxPrice);
      }
    }
    private void ApplyPagination()
    {
      this.lProducts = this.lProducts
    .Skip((this.filterFields.pageNumber - 1) * this.filterFields.pageSize)
    .Take(this.filterFields.pageSize);
    }
    private void ApplyCategoryFilter()
    {
      if (!string.IsNullOrWhiteSpace(this.filterFields.catName))
      {
        this.lProducts = this.lProducts.Where(p => p.Categories.Any(c => c.Name == this.filterFields.catName));
      }
    }
    private IQueryable<FilteredProducts> Build()
    {
      var filteredProducts = from productFiltered in this.lProducts
                             select new FilteredProducts(productFiltered.Id.ToString(),
                             productFiltered.Name,
                             productFiltered.Categories.Select(x => x.Name).ToArray(),
                             productFiltered.Price);
      return filteredProducts;
    }
    public IQueryable<FilteredProducts> Result()
    {
      this.ApplyBrandFilter();
      this.ApplyCategoryFilter();
      this.ApplyPriceFilter();
      this.ApplyPagination();
      return this.Build();
    }
  }
}
