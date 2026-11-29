using Smartemia.Domain.Enums;

namespace Smartemia.Application.Dtos;

public record PassagemRequest(string QrConteudo, SentidoAcesso Sentido);

public record PassagemResponse(bool Liberado, string Mensagem, string? NomeAluno, int Giros = 1);
