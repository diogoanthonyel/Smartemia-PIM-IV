using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Application.Dtos;
using Smartemia.Domain.Entidades;
using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Application.Servicos;

public class AlunoService
{
    private readonly IApplicationDbContext _db;
    private readonly IHashSenha _hash;
    private readonly IDataHora _dataHora;

    public AlunoService(IApplicationDbContext db, IHashSenha hash, IDataHora dataHora)
    {
        _db = db;
        _hash = hash;
        _dataHora = dataHora;
    }

    public async Task<UsuarioLogadoDto> RegistrarAsync(RegistroAlunoRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var cpf = new string(request.Cpf.Where(char.IsDigit).ToArray());

        var academia = await _db.Academias
            .FirstOrDefaultAsync(a => a.Id == request.AcademiaId, ct)
            ?? throw new RegraDeNegocioException("Academia não encontrada.");

        if (!academia.EstaOperacional)
            throw new RegraDeNegocioException("Esta academia não está ativa na plataforma.");
        if (!Domain.Comum.Documentos.CpfValido(cpf))
            throw new RegraDeNegocioException("CPF inválido. Confira os dígitos informados.");
        if (request.Senha.Length < 6)
            throw new RegraDeNegocioException("A senha deve ter pelo menos 6 caracteres.");
        if (await _db.Usuarios.AnyAsync(u => u.Email == email, ct))
            throw new RegraDeNegocioException("Já existe uma conta com este e-mail.");
        if (await _db.Alunos.AnyAsync(a => a.Cpf == cpf && a.AcademiaId == academia.Id, ct))
            throw new RegraDeNegocioException("Já existe um aluno com este CPF nesta academia.");

        var agora = _dataHora.Agora;

        var aluno = new Aluno
        {
            AcademiaId = academia.Id,
            Nome = request.Nome.Trim(),
            Cpf = cpf,
            Email = email,
            Telefone = request.Telefone,
            DataNascimento = request.DataNascimento,
            CriadoEm = agora
        };

        var usuario = new Usuario
        {
            Nome = aluno.Nome,
            Email = email,
            SenhaHash = _hash.Gerar(request.Senha),
            Perfil = PerfilUsuario.Aluno,
            Aluno = aluno,
            AcademiaId = academia.Id,
            CriadoEm = agora
        };

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync(ct);

        return new UsuarioLogadoDto(
            usuario.Id, usuario.Nome, usuario.Email, usuario.Perfil,
            aluno.Id, academia.Id, academia.Nome);
    }

    public async Task<MeuPerfilDto?> MeuPerfilAsync(int alunoId, CancellationToken ct = default)
    {
        var aluno = await _db.Alunos
            .Include(a => a.Assinaturas).ThenInclude(s => s.Plano)
            .Include(a => a.Assinaturas).ThenInclude(s => s.Mensalidades)
            .FirstOrDefaultAsync(a => a.Id == alunoId, ct);

        if (aluno is null) return null;

        var assinatura = aluno.AssinaturaVigente();

        var mensalidades = assinatura?.Mensalidades
            .OrderByDescending(m => m.Competencia)
            .Select(m => new MensalidadeDto(m.Id, m.Competencia, m.Vencimento, m.Valor, m.Status.ToString(), m.PagaEm))
            .ToList() ?? new List<MensalidadeDto>();

        return new MeuPerfilDto(
            aluno.Id, aluno.Nome, aluno.Email, aluno.QrToken, assinatura?.Id,
            assinatura?.Plano.Nome, assinatura?.Plano.PrecoMensal,
            assinatura?.Plano.AcessosPorSemana,
            assinatura?.Plano.PermiteAmigoTreino ?? false,
            assinatura?.Status.ToString(),
            assinatura?.MotivoBloqueio, mensalidades);
    }

    public async Task<Guid> RenovarQrTokenAsync(int alunoId, CancellationToken ct = default)
    {
        var aluno = await _db.Alunos.FirstOrDefaultAsync(a => a.Id == alunoId, ct)
            ?? throw new RegraDeNegocioException("Aluno não encontrado.");

        aluno.RenovarQrToken();
        await _db.SaveChangesAsync(ct);
        return aluno.QrToken;
    }

    public Task<bool> PerteceAAcademiaAsync(int alunoId, int academiaId, CancellationToken ct = default) =>
        _db.Alunos.AnyAsync(a => a.Id == alunoId && a.AcademiaId == academiaId, ct);

    public async Task<List<DateOnly>> MinhaFrequenciaAsync(int alunoId, CancellationToken ct = default)
    {
        var corte = _dataHora.Agora.AddDays(-120);

        var datas = await _db.RegistrosAcesso
            .Where(r => r.AlunoId == alunoId
                        && r.Resultado == Domain.Enums.ResultadoAcesso.Liberado
                        && r.Sentido == Domain.Enums.SentidoAcesso.Entrada
                        && r.DataHora >= corte)
            .Select(r => r.DataHora)
            .ToListAsync(ct);

        return datas
            .Select(DateOnly.FromDateTime)
            .Distinct()
            .OrderBy(d => d)
            .ToList();
    }

    public async Task<List<MeuAcessoDto>> MeusAcessosAsync(int alunoId, int limite = 20, CancellationToken ct = default) =>
        await _db.RegistrosAcesso
            .Where(r => r.AlunoId == alunoId)
            .OrderByDescending(r => r.DataHora)
            .Take(Math.Clamp(limite, 1, 100))
            .Select(r => new MeuAcessoDto(
                r.DataHora,
                r.Sentido.ToString(),
                r.Resultado.ToString(),
                r.Motivo))
            .ToListAsync(ct);

    public async Task<List<AlunoDto>> ListarAsync(int academiaId, CancellationToken ct = default)
    {
        var alunos = await _db.Alunos
            .Where(a => a.AcademiaId == academiaId)
            .Include(a => a.Assinaturas).ThenInclude(s => s.Plano)
            .OrderBy(a => a.Nome)
            .ToListAsync(ct);

        return alunos.Select(a =>
        {
            var assinatura = a.AssinaturaVigente();
            return new AlunoDto(
                a.Id, a.Nome, a.Cpf, a.Email, a.Telefone, a.Ativo,
                assinatura?.Plano.Nome, assinatura?.Status.ToString());
        }).ToList();
    }
}
