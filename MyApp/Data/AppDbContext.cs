using MyApp.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<RegisterTable> RegisterTable { get; set; }
   
    public DbSet<RegisterTable> AddParivar { get; set; }
  


    public DbSet<Relation> Relations { get; set; }

    public DbSet<Occupation> Occupations { get; set; }

   public DbSet<Member> Members{ get; set; }
   public DbSet<Cattle> Cattles{ get; set; }

  
}
