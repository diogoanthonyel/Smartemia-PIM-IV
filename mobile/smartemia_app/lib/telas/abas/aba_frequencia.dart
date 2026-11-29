import 'package:flutter/material.dart';

import '../../tema.dart';

class AbaFrequencia extends StatefulWidget {
  const AbaFrequencia({
    super.key,
    required this.diasTreinados,
    required this.metaSemanal,
    required this.aoAtualizar,
  });

  final List<DateTime> diasTreinados;

  final int? metaSemanal;

  final Future<void> Function() aoAtualizar;

  @override
  State<AbaFrequencia> createState() => _AbaFrequenciaState();
}

class _AbaFrequenciaState extends State<AbaFrequencia> {
  late DateTime _mesExibido = DateTime(
    DateTime.now().year,
    DateTime.now().month,
  );

  static const _meses = [
    'Janeiro',
    'Fevereiro',
    'Março',
    'Abril',
    'Maio',
    'Junho',
    'Julho',
    'Agosto',
    'Setembro',
    'Outubro',
    'Novembro',
    'Dezembro',
  ];

  Set<DateTime> get _dias =>
      widget.diasTreinados.map((d) => DateTime(d.year, d.month, d.day)).toSet();

  DateTime get _hoje {
    final agora = DateTime.now();
    return DateTime(agora.year, agora.month, agora.day);
  }

  bool get _treinouHoje => _dias.contains(_hoje);

  int get _sequencia {
    var dia = _treinouHoje ? _hoje : _hoje.subtract(const Duration(days: 1));
    var streak = 0;
    while (_dias.contains(dia)) {
      streak++;
      dia = dia.subtract(const Duration(days: 1));
    }
    return streak;
  }

  int get _treinosNaSemana {
    final diasDesdeSegunda = (_hoje.weekday + 6) % 7;
    final inicioSemana = _hoje.subtract(Duration(days: diasDesdeSegunda));
    return _dias
        .where((d) => !d.isBefore(inicioSemana) && !d.isAfter(_hoje))
        .length;
  }

  int get _treinosNoMes =>
      _dias.where((d) => d.year == _hoje.year && d.month == _hoje.month).length;

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: RefreshIndicator(
        onRefresh: widget.aoAtualizar,
        child: Center(
          child: ConstrainedBox(
            constraints: const BoxConstraints(maxWidth: 430),
            child: ListView(
              padding: const EdgeInsets.all(20),
              children: [
                const Text(
                  'Minha frequência',
                  style: TextStyle(fontSize: 24, fontWeight: FontWeight.bold),
                ),
                const SizedBox(height: 14),
                _bannerHoje(),
                const SizedBox(height: 14),
                Row(
                  children: [
                    Expanded(
                      child: _tile(
                        Icons.local_fire_department,
                        const Color(0xFFF59E0B),
                        '$_sequencia',
                        'dias seguidos',
                      ),
                    ),
                    const SizedBox(width: 10),
                    Expanded(
                      child: _tile(
                        Icons.calendar_today,
                        CoresSmartemia.azul,
                        widget.metaSemanal != null
                            ? '$_treinosNaSemana/${widget.metaSemanal}'
                            : '$_treinosNaSemana',
                        'nesta semana',
                      ),
                    ),
                    const SizedBox(width: 10),
                    Expanded(
                      child: _tile(
                        Icons.fitness_center,
                        CoresSmartemia.laranja,
                        '$_treinosNoMes',
                        'neste mês',
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 18),
                _calendario(),
                const SizedBox(height: 10),
                Center(
                  child: Text(
                    'Cada dia marcado é uma passagem sua pela catraca.',
                    style: TextStyle(color: Colors.grey.shade600, fontSize: 12),
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }

  Widget _bannerHoje() {
    final pago = _treinouHoje;

    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        gradient: pago ? null : CoresSmartemia.gradienteMarca,
        color: pago ? CoresSmartemia.sucesso : null,
        borderRadius: BorderRadius.circular(16),
      ),
      child: Row(
        children: [
          Icon(
            pago ? Icons.check_circle : Icons.schedule,
            color: Colors.white,
            size: 30,
          ),
          const SizedBox(width: 12),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  pago
                      ? 'O treino de hoje está pago!'
                      : 'Ainda falta o de hoje…',
                  style: const TextStyle(
                    color: Colors.white,
                    fontWeight: FontWeight.bold,
                    fontSize: 16,
                  ),
                ),
                Text(
                  pago
                      ? 'Sua entrada de hoje já está registrada.'
                      : 'Passe na Pulso e mantenha a sequência viva.',
                  style: const TextStyle(color: Colors.white70, fontSize: 13),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _tile(IconData icone, Color cor, String valor, String rotulo) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.symmetric(vertical: 14),
        child: Column(
          children: [
            Icon(icone, color: cor, size: 22),
            const SizedBox(height: 4),
            Text(
              valor,
              style: const TextStyle(fontSize: 20, fontWeight: FontWeight.w800),
            ),
            Text(
              rotulo,
              style: TextStyle(color: Colors.grey.shade600, fontSize: 12),
            ),
          ],
        ),
      ),
    );
  }

  Widget _calendario() {
    final primeiroDia = _mesExibido;
    final diasNoMes = DateTime(_mesExibido.year, _mesExibido.month + 1, 0).day;
    final colunaInicial = (primeiroDia.weekday + 6) % 7;

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(14),
        child: Column(
          children: [

            Row(
              children: [
                IconButton(
                  onPressed: () => setState(
                    () => _mesExibido = DateTime(
                      _mesExibido.year,
                      _mesExibido.month - 1,
                    ),
                  ),
                  icon: const Icon(Icons.chevron_left),
                ),
                Expanded(
                  child: Text(
                    '${_meses[_mesExibido.month - 1]} ${_mesExibido.year}',
                    textAlign: TextAlign.center,
                    style: const TextStyle(fontWeight: FontWeight.w700),
                  ),
                ),
                IconButton(
                  onPressed: () => setState(
                    () => _mesExibido = DateTime(
                      _mesExibido.year,
                      _mesExibido.month + 1,
                    ),
                  ),
                  icon: const Icon(Icons.chevron_right),
                ),
              ],
            ),

            Row(
              children: ['S', 'T', 'Q', 'Q', 'S', 'S', 'D']
                  .map(
                    (d) => Expanded(
                      child: Center(
                        child: Text(
                          d,
                          style: TextStyle(
                            color: Colors.grey.shade500,
                            fontWeight: FontWeight.w700,
                            fontSize: 12,
                          ),
                        ),
                      ),
                    ),
                  )
                  .toList(),
            ),
            const SizedBox(height: 6),

            for (
              var semana = 0;
              semana * 7 < colunaInicial + diasNoMes;
              semana++
            )
              Row(
                children: List.generate(7, (coluna) {
                  final numeroDia = semana * 7 + coluna - colunaInicial + 1;
                  if (numeroDia < 1 || numeroDia > diasNoMes) {
                    return const Expanded(child: SizedBox(height: 40));
                  }

                  final dia = DateTime(
                    _mesExibido.year,
                    _mesExibido.month,
                    numeroDia,
                  );
                  final treinou = _dias.contains(dia);
                  final ehHoje = dia == _hoje;
                  final futuro = dia.isAfter(_hoje);

                  return Expanded(
                    child: Padding(
                      padding: const EdgeInsets.all(2),
                      child: Container(
                        height: 36,
                        decoration: BoxDecoration(
                          color: treinou ? CoresSmartemia.laranja : null,
                          borderRadius: BorderRadius.circular(10),
                          border: ehHoje && !treinou
                              ? Border.all(color: CoresSmartemia.azul, width: 2)
                              : null,
                        ),
                        child: Center(
                          child: treinou
                              ? const Icon(
                                  Icons.check,
                                  color: Colors.white,
                                  size: 18,
                                )
                              : Text(
                                  '$numeroDia',
                                  style: TextStyle(
                                    color: futuro
                                        ? Colors.grey.shade300
                                        : Colors.grey.shade700,
                                    fontWeight: ehHoje
                                        ? FontWeight.w800
                                        : FontWeight.normal,
                                  ),
                                ),
                        ),
                      ),
                    ),
                  );
                }),
              ),
          ],
        ),
      ),
    );
  }
}
