using Microsoft.EntityFrameworkCore;
using BlazorWebApp.Models;

namespace BlazorWebApp.Data
{
    public class TranProcessingDbContext : DbContext
    {
        public TranProcessingDbContext(DbContextOptions<TranProcessingDbContext> options) : base(options)
        {
        }

        public DbSet<TranProcessing> TranProcessing { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure the TranProcessing entity
            modelBuilder.Entity<TranProcessing>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                // Map to actual database column names
                entity.Property(e => e.SenderAddress).HasColumnName("sender_address").IsRequired().HasMaxLength(100);
                entity.Property(e => e.ReceiverAddress).HasColumnName("receiver_address").IsRequired().HasMaxLength(100);
                entity.Property(e => e.FileName).HasColumnName("file_name").IsRequired().HasMaxLength(100);
                entity.Property(e => e.FilePath).HasColumnName("file_path").IsRequired().HasMaxLength(140);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
                
                // Table has triggers - disable OUTPUT clause for compatibility
                entity.ToTable("tranprocessing", t => t.HasTrigger("tranprocessing_trigger"));
            });
        }
    }
}
