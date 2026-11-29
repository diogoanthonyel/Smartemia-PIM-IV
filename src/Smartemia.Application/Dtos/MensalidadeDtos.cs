namespace Smartemia.Application.Dtos;

public record MensalidadeDto(
    int Id,
    DateOnly Competencia,
    DateOnly Vencimento,
    decimal Valor,
    string Status,
    DateTime? PagaEm);

public record PagarMensalidadeRequest(string FormaPagamento);

public record PixMensalidadeDto(
    int MensalidadeId,
    decimal Valor,
    DateOnly Vencimento,
    string Chave,
    string Beneficiario,
    string CodigoCopiaECola);
