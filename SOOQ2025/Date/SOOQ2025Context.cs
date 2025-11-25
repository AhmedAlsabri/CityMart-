using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.Models;
using Microsoft.EntityFrameworkCore.Metadata;


namespace SOOQ2025.Date
{
    public class SOOQ2025Context : IdentityDbContext<User>
    {
        public SOOQ2025Context() { }



        public SOOQ2025Context(DbContextOptions<SOOQ2025Context> options)
            : base(options)
        {
        }
       
        public virtual DbSet<Categories> Categoriess { get; set; } = null!;
        public virtual DbSet<Chating> Chatings { get; set; } = null!;
        public virtual DbSet<Order> Orders { get; set; } = null!;
        public virtual DbSet<Product> Products { get; set; } = null!;
        public virtual DbSet<Retrailer> Retrailers { get; set; } = null!;
        public virtual DbSet<Section> Sections { get; set; } = null!;
        public virtual DbSet<Sector> Sectors { get; set; } = null!;
        public virtual DbSet<Support> Supports { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<StatueOrder> StatueOrders { get; set; } = null!;
        public virtual DbSet<Wholesaler> Wholesalers { get; set; } = null!;
       // public  DbSet<Categories> Categoriess { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Wholesaler>()
                .HasKey(w => w.IdWho); // تحديد المفتاح الأساسي
        }
       // partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    // base.OnModelCreating(modelBuilder);
        //    base.OnModelCreating(modelBuilder);
        //}



    }
}
