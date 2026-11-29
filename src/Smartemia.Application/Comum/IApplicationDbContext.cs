using Microsoft.EntityFrameworkCore;
using Smartemia.Domain.Entidades;

namespace Smartemia.Application.Comum;

public interface IApplicationDbContext
{
    DbSet<Academia> Academias { get; }
    DbSet<FaturaPlataforma> Faturas { get; }
    DbSet<Aluno> Alunos { get; }
    DbSet<Plano> Planos { get; }
    DbSet<Assinatura> Assinaturas { get; }
    DbSet<Mensalidade> Mensalidades { get; }
    DbSet<RegistroAcesso> RegistrosAcesso { get; }
    DbSet<Catraca> Catracas { get; }
    DbSet<CodigoUsado> CodigosUsados { get; }
    DbSet<Usuario> Usuarios { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
