using Microsoft.EntityFrameworkCore; 

 

public class AppDbContext : DbContext 

{ 

public DbSet<Author> Authors { get; set; } 

public DbSet<Book> Books { get; set; } 

protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 

{ 

optionsBuilder.UseInMemoryDatabase("LazyLoadingDemoDb"); 

optionsBuilder.UseLazyLoadingProxies(); // Habilita lazy loading 

} 

} 