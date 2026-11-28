using FitLife_API.Domain;
using Microsoft.EntityFrameworkCore;

namespace FitLife_API.Data;

/// <summary>Ponte entre as classes C# e as tabelas do banco GymHub (Entity Framework Core).</summary>
public class GymHubContext : DbContext
{
    public GymHubContext(DbContextOptions<GymHubContext> options) : base(options) { }

    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Plano> Planos => Set<Plano>();
    public DbSet<Matricula> Matriculas => Set<Matricula>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();
    public DbSet<Frequencia> Frequencias => Set<Frequencia>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aluno>(e =>
        {
            e.ToTable("Alunos");
            e.HasKey(a => a.Id);
            e.Property(a => a.Nome).HasMaxLength(150).IsRequired();
            e.Property(a => a.Cpf).HasMaxLength(11).IsFixedLength().IsUnicode(false).IsRequired();
            e.Property(a => a.Email).HasMaxLength(150).IsRequired();
            e.Property(a => a.Telefone).HasMaxLength(20);
            e.HasIndex(a => a.Cpf).IsUnique();
            e.HasIndex(a => a.Email).IsUnique();
        });

        modelBuilder.Entity<Plano>(e =>
        {
            e.ToTable("Planos");
            e.HasKey(p => p.Id);
            e.Property(p => p.Nome).HasMaxLength(80).IsRequired();
            e.Property(p => p.Valor).HasColumnType("decimal(10,2)");
            e.HasIndex(p => p.Nome).IsUnique();
        });

        modelBuilder.Entity<Matricula>(e =>
        {
            e.ToTable("Matriculas");
            e.HasKey(m => m.Id);
            e.Property(m => m.Status).HasMaxLength(20).IsRequired();
            e.HasOne(m => m.Aluno).WithMany().HasForeignKey(m => m.AlunoId);
            e.HasOne(m => m.Plano).WithMany().HasForeignKey(m => m.PlanoId);
        });

        modelBuilder.Entity<Pagamento>(e =>
        {
            e.ToTable("Pagamentos");
            e.HasKey(p => p.Id);
            e.Property(p => p.Valor).HasColumnType("decimal(10,2)");
            e.Property(p => p.Status).HasMaxLength(20).IsRequired();
            e.HasOne(p => p.Matricula).WithMany().HasForeignKey(p => p.MatriculaId);
        });

        modelBuilder.Entity<Frequencia>(e =>
        {
            e.ToTable("Frequencias");
            e.HasKey(f => f.Id);
            e.HasOne(f => f.Aluno).WithMany().HasForeignKey(f => f.AlunoId);
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.HasKey(u => u.Id);
            e.Property(u => u.Email).HasMaxLength(150).IsRequired();
            e.Property(u => u.SenhaHash).HasMaxLength(255).IsRequired();
            e.Property(u => u.Perfil).HasMaxLength(20).IsRequired();
        });
    }
}
