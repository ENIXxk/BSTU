using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace DALMSQLXG
{
    public class MSQLXGContext : DbContext
    {
        public DbSet<WSRef> WSRefs { get; set; } = null!;
        public DbSet<Comment> Comments { get; set; } = null!;

        public MSQLXGContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data source=localhost; Initial Catalog=DAL11;TrustServerCertificate=True;User Id=UserPP123;Password=MyNewPassword!123?");
        }
    }   
}
