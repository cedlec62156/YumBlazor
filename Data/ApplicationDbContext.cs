using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using YumBlazor.Data.ViewModels;

namespace YumBlazor.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Category> Category { get; set; }
        public DbSet<Products> Product { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Products>().Property(product => product.Price).HasPrecision(10, 2);
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "a90d1104-3131-4ee9-81ba-751f28f50660", Name = ApplicationRoles.Admin, NormalizedName = "ADMIN", ConcurrencyStamp = "a90d1104-3131-4ee9-81ba-751f28f50660" },
                new IdentityRole { Id = "b1404d8c-aeab-4e42-8cab-808dd852af55", Name = ApplicationRoles.User, NormalizedName = "USER", ConcurrencyStamp = "b1404d8c-aeab-4e42-8cab-808dd852af55" }
            );
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Entrée" },
                new Category { Id = 2, Name = "Plat" },
                new Category { Id = 3, Name = "Dessert" }
            );
            builder.Entity<Products>().HasData(
                new Products { Id = 1, Name = "Soupe à l'oignon", Price = 6.50m, Description = "Soupe gratinée à l'oignon et au fromage.", CategoryId = 1 },
                new Products { Id = 2, Name = "Salade niçoise", Price = 7.00m, Description = "Salade fraîche aux légumes, œuf et thon.", CategoryId = 1 },
                new Products { Id = 3, Name = "Quiche lorraine", Price = 6.75m, Description = "Quiche traditionnelle aux lardons.", CategoryId = 1 },
                new Products { Id = 4, Name = "Boeuf bourguignon", Price = 18.50m, Description = "Bœuf mijoté au vin rouge, servi avec des légumes.", CategoryId = 2 },
                new Products { Id = 5, Name = "Poulet rôti", Price = 16.00m, Description = "Poulet rôti accompagné de pommes de terre.", CategoryId = 2 },
                new Products { Id = 6, Name = "Ratatouille", Price = 14.00m, Description = "Légumes du soleil mijotés aux herbes de Provence.", CategoryId = 2 },
                new Products { Id = 7, Name = "Tarte aux pommes", Price = 6.00m, Description = "Tarte aux pommes maison.", CategoryId = 3 },
                new Products { Id = 8, Name = "Mousse au chocolat", Price = 5.50m, Description = "Mousse légère au chocolat noir.", CategoryId = 3 },
                new Products { Id = 9, Name = "Crème brûlée", Price = 6.25m, Description = "Crème à la vanille avec une fine couche caramélisée.", CategoryId = 3 }
            );
        }
    }
}
