using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;

namespace Smartemia.Infrastructure.Persistencia;

public class ProceduresBanco : IProceduresBanco
{
    private readonly SmartemiaDbContext _db;

    public ProceduresBanco(SmartemiaDbContext db) => _db = db;

    public Task<int> GerarMensalidadesAsync(CancellationToken ct = default) =>
        _db.Database.ExecuteSqlRawAsync("EXEC dbo.sp_GerarMensalidades", ct);

    public Task<int> BloquearInadimplentesAsync(int diasTolerancia, CancellationToken ct = default) =>
        _db.Database.ExecuteSqlRawAsync(
            "EXEC dbo.sp_BloquearInadimplentes @DiasTolerancia = {0}", new object[] { diasTolerancia }, ct);
}
