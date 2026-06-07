using ConsignadoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsignadoApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<PropostaCreditoPessoal> PropostasCreditoPessoal { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PropostaCreditoPessoal>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CPF).HasMaxLength(14).IsRequired();
                entity.Property(e => e.NomeCompleto).HasMaxLength(150).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Telefone).HasMaxLength(20);
                entity.Property(e => e.ValorSolicitado).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TaxaJurosMensal).HasColumnType("decimal(5,4)");
                entity.Property(e => e.ValorParcela).HasColumnType("decimal(18,2)");
                entity.Property(e => e.RendaMensal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ValorPatrimonio).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Status).HasMaxLength(50).HasDefaultValue("Pendente");
                entity.Property(e => e.Finalidade).HasMaxLength(200);
            });
        }
    }
}