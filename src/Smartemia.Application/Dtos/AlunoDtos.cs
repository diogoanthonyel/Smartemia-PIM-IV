namespace Smartemia.Application.Dtos;

public record AlunoDto(
    int Id,
    string Nome,
    string Cpf,
    string Email,
    string? Telefone,
    bool Ativo,
    string? PlanoAtual,
    string? StatusAssinatura);

public record MeuAcessoDto(DateTime DataHora, string Sentido, string Resultado, string? Motivo);

public record MeuPerfilDto(
    int Id,
    string Nome,
    string Email,
    Guid QrToken,
    int? AssinaturaId,
    string? PlanoAtual,
    decimal? PrecoMensal,
    int? AcessosPorSemana,
    bool AmigoTreino,
    string? StatusAssinatura,
    string? MotivoBloqueio,
    List<MensalidadeDto> Mensalidades);
