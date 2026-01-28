using Microsoft.EntityFrameworkCore;

namespace SearchEngine;

public class AppDbContext : DbContext
{
  public DbSet<Products> Products { get; set; }
  public DbSet<Category> Category { get; set; }

  public AppDbContext(DbContextOptions options) : base(options)
  {

  }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseSqlite("Data Source=source.db")
    .UseSeeding((context, flag) =>
    {
      Category catElectronic = new(Guid.CreateVersion7(),"Electronica");
      Category catFood = new(Guid.CreateVersion7(),"Food");
      Category catToys = new(Guid.CreateVersion7(),"Toy");

      Products prodLaptopCyborg = new(Guid.CreateVersion7(),"Cyborg","MSI",1000);
      Products prodLaptopLegion = new(Guid.CreateVersion7(),"Legion 7","Lenovo",2400);
      

      Products prodBuzzLigthYear = new(Guid.CreateVersion7(),"BuzzLigthYear","ToyStory",20);
      Products prodBuddy = new(Guid.CreateVersion7(),"Buddy","ToyStory",80);

      Products prodPopCorn = new(Guid.CreateVersion7(),"PopCorn","CasCa", 2);
      Products prodIceCream = new(Guid.CreateVersion7(),"IceCream","BinBom", 3.7);

      prodLaptopCyborg.Categories.Add(catElectronic);
      prodLaptopLegion.Categories.Add(catElectronic);

      prodBuzzLigthYear.Categories.Add(catToys);
      prodBuddy.Categories.Add(catToys);

      prodPopCorn.Categories.Add(catFood);
      prodIceCream.Categories.Add(catFood);

      context.Set<Category>().AddRange([catElectronic,catFood,catToys]);
     context.Set<Products>().AddRange([prodBuddy,prodBuzzLigthYear,prodIceCream,prodPopCorn,prodLaptopCyborg,prodLaptopLegion]);
      
      context.SaveChanges();

    });
    base.OnConfiguring(optionsBuilder);
  }
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    var proEntity = modelBuilder.Entity<Products>();
    proEntity.HasKey(x => x.Id);
    proEntity.Property(x => x.Name)
      .HasMaxLength(80)
      .IsRequired();
    proEntity.Property(x => x.Price);

    var catEntity = modelBuilder.Entity<Category>();
    catEntity.HasKey(x => x.Id);
    catEntity.Property(x => x.Name)
      .HasMaxLength(80);

    proEntity.HasMany(p => p.Categories)
      .WithMany(p => p.Products);




    base.OnModelCreating(modelBuilder);
  }

}