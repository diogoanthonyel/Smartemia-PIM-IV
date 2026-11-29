namespace Smartemia.Application.Dtos;

public record PresenteDto(int AlunoId, string Nome, DateTime EntradaEm);

public record FluxoDiaDto(
    DateOnly Data,
    int Entradas,
    int Saidas,
    int AcessosNegados,
    int PresentesAgora,
    List<FluxoHoraDto> PorHora);

public record FluxoHoraDto(int Hora, int Entradas, int Saidas);

public record RegistroAcessoDto(
    long Id,
    DateTime DataHora,
    string? Aluno,
    string Catraca,
    string Sentido,
    string Resultado,
    string? Motivo);

public record EstatisticasAcademiaDto(
    int DiasAnalisados,
    int AlunosAtivos,
    int AlunosInativos,
    int AssinaturasAtivas,
    int AssinaturasBloqueadas,
    int AssinaturasAguardandoPagamento,
    int? HoraMaisAtiva,
    int? HoraMenosAtiva,
    List<EntradasHoraDto> EntradasPorHora,
    List<EntradasDiaSemanaDto> EntradasPorDiaSemana,
    List<AlunoFrequenteDto> AlunosMaisFrequentes);

public record EntradasHoraDto(int Hora, int Entradas);

public record EntradasDiaSemanaDto(int DiaSemana, string Nome, int Entradas);

public record AlunoFrequenteDto(
    int AlunoId, string Nome, int DiasTreinados, int Entradas, DateTime UltimaEntrada);

public record FaturamentoDto(
    decimal RecebidoMesAtual,
    decimal EmAbertoMesAtual,
    decimal RecebidoMesAnterior,
    int MensalidadesPagasMesAtual,
    List<FaturamentoMesDto> Meses);

public record FaturamentoMesDto(
    DateOnly Competencia,
    decimal Recebido,
    decimal EmAberto,
    int Pagas,
    int Pendentes);
