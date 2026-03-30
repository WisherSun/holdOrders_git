using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace holdOrders.Models
{
    public partial class HoldOrdersContext : DbContext
    {
        public HoldOrdersContext()
            : base("name=HoldOrdersContext")
        {
        }

        public virtual DbSet<HoldOrders> HoldOrders { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HoldOrders>()
                .Property(e => e.OrderID)
                .IsUnicode(false);

            modelBuilder.Entity<HoldOrders>()
                .Property(e => e.Name)
                .IsUnicode(false); 

            modelBuilder.Entity<HoldOrders>()
                .Property(e => e.CustID)
                .IsUnicode(false);

            modelBuilder.Entity<HoldOrders>()
                .Property(e => e.SpecID)
                .IsUnicode(false);

            modelBuilder.Entity<HoldOrders>()
                .Property(e => e.CADDrawingID)
                .IsUnicode(false);

            modelBuilder.Entity<HoldOrders>()
                .Property(e => e.SalesCode)
                .IsUnicode(false);

            modelBuilder.Entity<HoldOrders>()
                .Property(e => e.RepName)
                .IsUnicode(false);
        }
    }
}
