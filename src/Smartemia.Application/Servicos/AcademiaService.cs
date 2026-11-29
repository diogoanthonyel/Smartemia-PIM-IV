using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Application.Dtos;
using Smartemia.Domain.Entidades;
using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Application.Servicos;

public class AcademiaService
{
    private readonly IApplicationDbContext _db;
    private readonly IHashSenha _hash;
    private readonly IDataHora _dataHora;

    public AcademiaService(IApplicationDbContext db, IHashSenha hash, IDataHora dataHora)
    {
        _db = db;
        _hash = hash;
        _dataHora = dataHora;
    }

    public async Task<AcademiaDto> CadastrarAsync(CadastroAcademiaRequest request, CancellationToken ct = default)
    {
        var cnpj = new string(request.Cnpj.Where(char.IsDigit).ToArray());
        var email = request.Email.Trim().ToLowerInvariant();

        if (!Domain.Comum.Documentos.CnpjValido(cnpj))
            throw new RegraDeNegocioException("CNPJ inválido. Confira os dígitos informados.");
        if (request.Senha.Length < 6)
            throw new RegraDeNegocioException("A senha deve ter pelo menos 6 caracteres.");
        if (string.IsNullOrWhiteSpace(request.NomeAcademia) || string.IsNullOrWhiteSpace(request.NomeGestor))
            throw new RegraDeNegocioException("Informe o nome da academia e o nome do gestor.");
        if (await _db.Academias.AnyAsync(a => a.Cnpj == cnpj, ct))
            throw new RegraDeNegocioException("Já existe uma academia cadastrada com este CNPJ.");
        if (await _db.Usuarios.AnyAsync(u => u.Email == email, ct))
            throw new RegraDeNegocioException("Já existe uma conta com este e-mail.");

        var agora = _dataHora.Agora;

        var cep = request.Cep is null
            ? null
            : new string(request.Cep.Where(char.IsDigit).ToArray());
        if (cep is not null && cep.Length != 8)
            throw new RegraDeNegocioException("CEP deve conter 8 dígitos.");

        var academia = new Academia
        {
            Nome = request.NomeAcademia.Trim(),
            Cnpj = cnpj,
            Cep = cep,
            Logradouro = request.Logradouro?.Trim(),
            Bairro = request.Bairro?.Trim(),
            Cidade = request.Cidade.Trim(),
            Uf = request.Uf.Trim().ToUpperInvariant(),
            EmailContato = email,
            Telefone = request.Telefone,
            CriadaEm = agora
        };

        var gestor = new Usuario
        {
            Nome = request.NomeGestor.Trim(),
            Email = email,
            SenhaHash = _hash.Gerar(request.Senha),
            Perfil = PerfilUsuario.Gestor,
            Academia = academia,
            CriadoEm = agora
        };

        _db.Usuarios.Add(gestor);
        await _db.SaveChangesAsync(ct);

        return Mapear(academia);
    }

    public async Task<List<AcademiaDto>> ListarAsync(StatusAcademia? status = null, CancellationToken ct = default)
    {
        var query = _db.Academias.AsQueryable();
        if (status is not null) query = query.Where(a => a.Status == status);

        var academias = await query.OrderBy(a => a.Nome).ToListAsync(ct);
        return academias.Select(Mapear).ToList();
    }

    public async Task<string> AprovarAsync(int academiaId, CancellationToken ct = default)
    {
        var academia = await _db.Academias.FirstOrDefaultAsync(a => a.Id == academiaId, ct)
            ?? throw new RegraDeNegocioException("Academia não encontrada.");

        academia.Aprovar(_dataHora.Agora);

        var chave = $"catraca-{Guid.NewGuid():N}";
        _db.Catracas.Add(new Catraca
        {
            Academia = academia,
            Codigo = $"CAT-{academiaId:000}-01",
            Descricao = $"Catraca principal — {academia.Nome}",
            ChaveApi = chave
        });

        var hoje = _dataHora.Hoje;
        _db.Faturas.Add(new FaturaPlataforma
        {
            Academia = academia,
            Competencia = new DateOnly(hoje.Year, hoje.Month, 1),
            Vencimento = hoje.AddDays(7),
            Valor = academia.MensalidadePlataforma
        });

        await _db.SaveChangesAsync(ct);
        return chave;
    }

    public async Task RejeitarAsync(int academiaId, string motivo, CancellationToken ct = default)
    {
        var academia = await _db.Academias.FirstOrDefaultAsync(a => a.Id == academiaId, ct)
            ?? throw new RegraDeNegocioException("Academia não encontrada.");

        academia.Rejeitar(string.IsNullOrWhiteSpace(motivo) ? "Cadastro não aprovado." : motivo);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<AcademiaDto> ObterAsync(int academiaId, CancellationToken ct = default)
    {
        var academia = await _db.Academias.FirstOrDefaultAsync(a => a.Id == academiaId, ct)
            ?? throw new RegraDeNegocioException("Academia não encontrada.");
        return Mapear(academia);
    }

    public async Task SuspenderAsync(int academiaId, string motivo, CancellationToken ct = default)
    {
        var academia = await _db.Academias.FirstOrDefaultAsync(a => a.Id == academiaId, ct)
            ?? throw new RegraDeNegocioException("Academia não encontrada.");

        academia.Suspender(string.IsNullOrWhiteSpace(motivo) ? "Suspensa pelo suporte Smartemia." : motivo);
        await _db.SaveChangesAsync(ct);
    }

    public async Task ReativarAsync(int academiaId, CancellationToken ct = default)
    {
        var academia = await _db.Academias.FirstOrDefaultAsync(a => a.Id == academiaId, ct)
            ?? throw new RegraDeNegocioException("Academia não encontrada.");

        academia.Reativar();
        await _db.SaveChangesAsync(ct);
    }

    public async Task<List<CatracaDto>> CatracasAsync(int academiaId, CancellationToken ct = default) =>
        await _db.Catracas
            .Where(c => c.AcademiaId == academiaId)
            .OrderBy(c => c.Codigo)
            .Select(c => new CatracaDto(c.Id, c.Codigo, c.Descricao, c.ChaveApi, c.Ativa))
            .ToListAsync(ct);

    public async Task<List<AcademiaMetricasDto>> MetricasAsync(CancellationToken ct = default)
    {
        var hoje = _dataHora.Hoje.ToDateTime(TimeOnly.MinValue);
        var seteDias = hoje.AddDays(-6);

        return await _db.Academias
            .OrderBy(a => a.Nome)
            .Select(a => new AcademiaMetricasDto(
                a.Id,
                a.Nome,
                a.Cidade,
                a.Uf,
                a.Status.ToString(),
                a.Alunos.Count,
                a.Usuarios.Count(u => u.Perfil == PerfilUsuario.Gestor || u.Perfil == PerfilUsuario.Recepcao),
                _db.Assinaturas.Count(s => s.Aluno.AcademiaId == a.Id && s.Status == StatusAssinatura.Ativa),
                _db.Assinaturas.Count(s => s.Aluno.AcademiaId == a.Id && s.Status == StatusAssinatura.Bloqueada),
                _db.RegistrosAcesso.Count(r => r.AcademiaId == a.Id && r.DataHora >= hoje),
                _db.RegistrosAcesso.Count(r => r.AcademiaId == a.Id && r.DataHora >= seteDias)))
            .ToListAsync(ct);
    }

    private static AcademiaDto Mapear(Academia a) => new(
        a.Id, a.Nome, a.Cnpj, a.Cep, a.Logradouro, a.Bairro, a.Cidade, a.Uf,
        a.EmailContato, a.Telefone, a.Status.ToString(), a.CriadaEm,
        a.AprovadaEm, a.MotivoRejeicao);
}
