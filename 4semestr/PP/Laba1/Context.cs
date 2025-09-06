using DAL11;
using Microsoft.EntityFrameworkCore;
using REPO;
//using Microsoft.Extensions.Options;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace DAL11
{
    public class Context : DbContext
    {
        public Context() : base()
        {
            Database.EnsureCreated();
        }
        public DbSet<WSRef> WSRefs { get; set; }
        public DbSet<Comment> Comments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data source=localhost; Initial Catalog=DAL11;TrustServerCertificate=True;User Id=UserPP123;Password=MyNewPassword!123?");

            //optionsBuilder.UseSqlServer(@"Data source=localhost; Initial Catalog=DAL11; Trusted_Connection=True; TrustServerCertificate=True; Integrated Security=True;");
        }
    }
}

//new SqlServerDbContextOptionsExtensions.UseSqlServer    ("xx") 
////DbContextOptions<Context> options = new DbContextOptions<Context>();
//public Context(DbContextOptions<Context> options) : base(options)
//optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=helloappdb;Trusted_Connection=True; Trusted_Connection=True;");
//optionsBuilder.UseSqlServer(@"Server=172.16.193.88;Database=WXXX;MultipleActiveResultSets=true;Trusted_Connection=True;User Id=nnnnnnnnnnnnn;Password=mmmmm");