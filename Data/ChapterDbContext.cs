
using Chapter.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.API.Data;

public class ChapterDbContext : DbContext
{
    public ChapterDbContext(DbContextOptions<ChapterDbContext> options)
        : base(options)
    {
    }

    public DbSet<Livro> Livros => Set<Livro>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Livro>(entity =>
        {
            entity.ToTable("Livros");
            entity.HasKey(l => l.Id);

            entity.Property(l => l.Titulo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .IsRequired();

            entity.Property(l => l.QuantidadePaginas);
            entity.Property(l => l.Disponivel);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Email)
                .HasMaxLength(255)
                .IsUnicode(false)
                .IsRequired();

            entity.HasIndex(u => u.Email).IsUnique();

            entity.Property(u => u.Senha)
                .HasMaxLength(120)
                .IsUnicode(false)
                .IsRequired();
        });
    }
}
