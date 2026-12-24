using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace DALRecepies
{
    public class RecipesContext : DbContext
    {
        public DbSet<Kitchen> Kitchens { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<Specific_recipes> SpecificRecipes { get; set; }

        public RecipesContext()
        {
        }

        public RecipesContext(DbContextOptions<RecipesContext> options) : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Server=.;Database=RecipesDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. התאמות מבנה בעזרת Fluent API
            modelBuilder.Entity<Menu>(entity =>
            {
                entity.Property(m => m.Description)
                      .HasMaxLength(250);

                entity.Property(m => m.EstimatedHours)
                      .HasDefaultValue(1);

                // הגדרת Cascade Deletion מפורשת בין תפריט למתכונים שלו
                entity.HasMany(m => m.Specific_Recipes)
                      .WithOne(r => r.ParentMenu)
                      .HasForeignKey(r => r.MenuId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Kitchen>().HasData(
                new Kitchen { Id = 100, Name = "אפייה פרווה" },
                new Kitchen { Id = 101, Name = "מטבח חלבי" }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu
                {
                    Id = 100,
                    Name = "מאפים ועוגות לשבת",
                    Description = "עוגות שמרים ועוגיות ללא מיקסר",
                    EstimatedHours = 3,
                    ServingsCount = 12,
                    KitchenId = 100
                },
                new Menu
                {
                    Id = 101,
                    Name = "ארוחת ערב חלבית",
                    Description = "פסטות ופשטידות",
                    EstimatedHours = 2,
                    ServingsCount = 6,
                    KitchenId = 101
                }
            );

            modelBuilder.Entity<        Specific_recipes>().HasData(
                new Specific_recipes { Id = 100, Name = "עוגת שמרים שוקולד", MenuId = 100 },
                new Specific_recipes { Id = 101, Name = "עוגיות שוקולד צ'יפס פרווה", MenuId = 100 },
                new Specific_recipes { Id = 102, Name = "לזניה גבינות", MenuId = 101 }
            );
        }
    }
}

