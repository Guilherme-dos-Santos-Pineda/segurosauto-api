using Microsoft.EntityFrameworkCore;
using SegurosAuto.Api.Domain;

namespace SegurosAuto.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Apolice> Apolices => Set<Apolice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Apolice>(apolice =>
        {
            apolice.ToTable("Apolices");

            apolice.Property(a => a.Numero)
                .HasMaxLength(13)
                .IsRequired();

            apolice.HasIndex(a => a.Numero).IsUnique();

            apolice.Property(a => a.CpfCnpj)
                .HasMaxLength(14)
                .IsRequired();

            apolice.Property(a => a.PlacaVeiculo)
                .HasMaxLength(7)
                .IsRequired();

            apolice.Property(a => a.ValorPremio)
                .HasColumnType("decimal(18,2)");

            // Persistido como texto ("Ativa", "Cancelada", "Expirada") para
            // facilitar a leitura do banco e as consultas SQL diretas.
            apolice.Property(a => a.Status)
                .HasConversion<string>()
                .HasMaxLength(20);
        });
    }
}
