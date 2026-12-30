using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Slug).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.IsVisible).IsRequired();
                entity.Property(e => e.ImagePath).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                builder.Entity<Category>()
                    .HasIndex(c => c.Slug)
                    .IsUnique();
            });

            //builder.Entity<Product>(entity =>
            //{
            //    entity.HasKey(e => e.Id);
            //    entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            //    entity.Property(e => e.Price).IsRequired().HasColumnType("decimal(18,2)");
            //    entity.Property(e => e.CategoryId).IsRequired();
            //    entity.HasOne(p => p.Category)
            //        .WithMany()
            //        .HasForeignKey(p => p.CategoryId)
            //        .OnDelete(DeleteBehavior.Cascade);
            //});
        }
    }
}
