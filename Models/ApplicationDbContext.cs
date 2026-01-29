using IdentityTP.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IdentityTP.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

    public DbSet<Produit> Produits => Set<Produit>();
    public DbSet<PanierParUser> Paniers => Set<PanierParUser>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<PanierParUser>()
            .HasOne(p => p.Produit)
            .WithMany()
            .HasForeignKey(p => p.ProduitId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}