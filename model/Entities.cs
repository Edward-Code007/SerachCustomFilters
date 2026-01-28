namespace SearchEngine;

public record Category(Guid Id, string Name)
{
  public ICollection<Products> Products { get; set; } = new List<Products>();

}
public record Products(Guid Id, string Name, string Brand, double Price)
{
  public ICollection<Category> Categories { get; set; } = new List<Category>();

}