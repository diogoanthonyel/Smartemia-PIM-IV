namespace Smartemia.Application.Dtos;

public record CadastroAcademiaRequest(
    string NomeAcademia,
    string Cnpj,
    string? Cep,
    string? Logradouro,
    string? Bairro,
    string Cidade,
    string Uf,
    string? Telefone,
    string NomeGestor,
    string Email,
    string Senha);

public record AcademiaDto(
    int Id,
    string Nome,
    string Cnpj,
    string? Cep,
    string? Logradouro,
    string? Bairro,
    string Cidade,
    string Uf,
    string EmailContato,
    string? Telefone,
    string Status,
    DateTime CriadaEm,
    DateTime? AprovadaEm,
    string? MotivoRejeicao);

public record AcademiaMetricasDto(
    int Id,
    string Nome,
    string Cidade,
    string Uf,
    string Status,
    int Alunos,
    int Funcionarios,
    int AssinaturasAtivas,
    int AssinaturasBloqueadas,
    int AcessosHoje,
    int Acessos7Dias);

public record RejeitarAcademiaRequest(string Motivo);

public record CatracaDto(int Id, string Codigo, string? Descricao, string ChaveApi, bool Ativa);

public record FaturaDto(
    int Id,
    DateOnly Competencia,
    DateOnly Vencimento,
    decimal Valor,
    string Status,
    DateTime? PagaEm);

public record FinanceiroPlataformaDto(
    decimal RecebidoMesAtual,
    decimal EmAbertoTotal,
    decimal VencidoTotal,
    int AcademiasAtivas,
    int AcademiasSuspensas,
    List<FaturamentoMesDto> Meses,
    List<FaturaPendenteDto> Pendentes);

public record FaturaPendenteDto(
    int FaturaId,
    int AcademiaId,
    string Academia,
    DateOnly Competencia,
    DateOnly Vencimento,
    decimal Valor,
    string Status);

public record FuncionarioDto(
    int Id, string Nome, string Email, string Perfil, bool Ativo, DateTime CriadoEm);

public record CriarFuncionarioRequest(string Nome, string Email, string Senha);

public record CriarPlanoRequest(
    string Nome,
    string? Descricao,
    decimal PrecoMensal,
    int? AcessosPorSemana,
    bool PermiteAmigoTreino = false);
