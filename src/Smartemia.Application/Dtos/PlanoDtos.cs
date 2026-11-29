namespace Smartemia.Application.Dtos;

public record PlanoDto(
    int Id,
    string Nome,
    string? Descricao,
    decimal PrecoMensal,
    int FidelidadeMeses,
    int? AcessosPorSemana,
    bool PermiteAmigoTreino);

public record AssinarPlanoRequest(int PlanoId);

public record AssinaturaDto(
    int Id,
    string Plano,
    decimal PrecoMensal,
    DateTime InicioEm,
    string Status,
    string? MotivoBloqueio);
