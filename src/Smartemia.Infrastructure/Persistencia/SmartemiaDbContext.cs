using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Domain.Entidades;

namespace Smartemia.Infrastructure.Persistencia;

public class SmartemiaDbContext : DbContext, IApplicationDbContext
{
    public SmartemiaDbContext(DbContextOptions<SmartemiaDbContext> options) : base(options) { }

    public DbSet<Academia> Academias => Set<Academia>();
    public DbSet<FaturaPlataforma> Faturas => Set<FaturaPlataforma>();
    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Plano> Planos => Set<Plano>();
    public DbSet<Assinatura> Assinaturas => Set<Assinatura>();
    public DbSet<Mensalidade> Mensalidades => Set<Mensalidade>();
    public DbSet<RegistroAcesso> RegistrosAcesso => Set<RegistroAcesso>();
    public DbSet<Catraca> Catracas => Set<Catraca>();
    public DbSet<CodigoUsado> CodigosUsados => Set<CodigoUsado>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Academia>(e =>
        {
            e.Property(a => a.Nome).HasMaxLength(150).IsRequired();
            e.Property(a => a.Cnpj).HasMaxLength(14).IsRequired();
            e.Property(a => a.Cep).HasMaxLength(8);
            e.Property(a => a.Logradouro).HasMaxLength(200);
            e.Property(a => a.Bairro).HasMaxLength(100);
            e.Property(a => a.Cidade).HasMaxLength(100).IsRequired();
            e.Property(a => a.Uf).HasMaxLength(2).IsRequired();
            e.Property(a => a.EmailContato).HasMaxLength(150).IsRequired();
            e.Property(a => a.Telefone).HasMaxLength(20);
            e.Property(a => a.MotivoRejeicao).HasMaxLength(300);
            e.Property(a => a.MensalidadePlataforma).HasPrecision(10, 2);
            e.HasIndex(a => a.Cnpj).IsUnique();
        });

        mb.Entity<FaturaPlataforma>(e =>
        {
            e.Property(f => f.Valor).HasPrecision(10, 2);
            e.Property(f => f.FormaPagamento).HasMaxLength(40);
            e.HasOne(f => f.Academia).WithMany(a => a.Faturas)
                .HasForeignKey(f => f.AcademiaId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(f => new { f.AcademiaId, f.Competencia }).IsUnique();
        });

        mb.Entity<Aluno>(e =>
        {
            e.Property(a => a.Nome).HasMaxLength(150).IsRequired();
            e.Property(a => a.Cpf).HasMaxLength(11).IsRequired();
            e.Property(a => a.Email).HasMaxLength(150).IsRequired();
            e.Property(a => a.Telefone).HasMaxLength(20);
            e.HasOne(a => a.Academia).WithMany(ac => ac.Alunos)
                .HasForeignKey(a => a.AcademiaId).OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(a => new { a.AcademiaId, a.Cpf }).IsUnique();
            e.HasIndex(a => a.QrToken).IsUnique();
        });

        mb.Entity<Plano>(e =>
        {
            e.Property(p => p.Nome).HasMaxLength(80).IsRequired();
            e.Property(p => p.Descricao).HasMaxLength(300);
            e.Property(p => p.PrecoMensal).HasPrecision(10, 2);
            e.HasOne(p => p.Academia).WithMany(a => a.Planos)
                .HasForeignKey(p => p.AcademiaId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Assinatura>(e =>
        {
            e.ToTable(tb => tb.HasTrigger("TR_Assinatura_Auditoria"));
            e.Property(s => s.MotivoBloqueio).HasMaxLength(300);
            e.HasOne(s => s.Aluno).WithMany(a => a.Assinaturas)
                .HasForeignKey(s => s.AlunoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Plano).WithMany(p => p.Assinaturas)
                .HasForeignKey(s => s.PlanoId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(s => new { s.AlunoId, s.Status });
        });

        mb.Entity<Mensalidade>(e =>
        {
            e.ToTable(tb => tb.HasTrigger("TR_Mensalidade_DesbloqueioAutomatico"));
            e.Property(m => m.Valor).HasPrecision(10, 2);
            e.Property(m => m.FormaPagamento).HasMaxLength(40);
            e.HasOne(m => m.Assinatura).WithMany(s => s.Mensalidades)
                .HasForeignKey(m => m.AssinaturaId).OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(m => new { m.AssinaturaId, m.Competencia }).IsUnique();
            e.HasIndex(m => new { m.Status, m.Vencimento });
        });

        mb.Entity<RegistroAcesso>(e =>
        {
            e.Property(r => r.Motivo).HasMaxLength(300);
            e.HasOne(r => r.Aluno).WithMany(a => a.Acessos)
                .HasForeignKey(r => r.AlunoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Catraca).WithMany(c => c.Acessos)
                .HasForeignKey(r => r.CatracaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Academia).WithMany()
                .HasForeignKey(r => r.AcademiaId).OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(r => new { r.AcademiaId, r.DataHora });
            e.HasIndex(r => new { r.AlunoId, r.DataHora });
        });

        mb.Entity<Catraca>(e =>
        {
            e.Property(c => c.Codigo).HasMaxLength(20).IsRequired();
            e.Property(c => c.Descricao).HasMaxLength(150);
            e.Property(c => c.ChaveApi).HasMaxLength(100).IsRequired();
            e.HasOne(c => c.Academia).WithMany(a => a.Catracas)
                .HasForeignKey(c => c.AcademiaId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(c => c.Codigo).IsUnique();
            e.HasIndex(c => c.ChaveApi).IsUnique();
        });

        mb.Entity<CodigoUsado>(e =>
        {
            e.HasOne(c => c.Aluno).WithMany()
                .HasForeignKey(c => c.AlunoId).OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(c => new { c.AlunoId, c.Janela, c.ComAmigo }).IsUnique();
            e.HasIndex(c => c.UsadoEm);
        });

        mb.Entity<Usuario>(e =>
        {
            e.Property(u => u.Nome).HasMaxLength(150).IsRequired();
            e.Property(u => u.Email).HasMaxLength(150).IsRequired();
            e.Property(u => u.SenhaHash).HasMaxLength(200).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.HasOne(u => u.Aluno).WithOne()
                .HasForeignKey<Usuario>(u => u.AlunoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(u => u.Academia).WithMany(a => a.Usuarios)
                .HasForeignKey(u => u.AcademiaId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
