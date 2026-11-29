import 'package:flutter/material.dart';

import '../../api/api_client.dart';
import '../../tema.dart';
import '../tela_pagamento.dart';
import '../tela_planos.dart';

class AbaFinanceiro extends StatefulWidget {
  const AbaFinanceiro({
    super.key,
    required this.perfil,
    required this.aoAtualizar,
  });

  final Map<String, dynamic> perfil;
  final Future<void> Function() aoAtualizar;

  @override
  State<AbaFinanceiro> createState() => _AbaFinanceiroState();
}

class _AbaFinanceiroState extends State<AbaFinanceiro> {
  bool _ocupado = false;

  List<Map<String, dynamic>> get _mensalidades =>
      (widget.perfil['mensalidades'] as List<dynamic>? ?? [])
          .cast<Map<String, dynamic>>();

  Future<void> _abrirPagamento(Map<String, dynamic> mensalidade) async {
    final pago = await Navigator.of(context).push<bool>(
      MaterialPageRoute(
        builder: (_) => TelaPagamento(
          mensalidadeId: mensalidade['id'] as int,
          valor: (mensalidade['valor'] as num).toDouble(),
        ),
      ),
    );

    if (pago != true || !mounted) return;

    ScaffoldMessenger.of(context).showSnackBar(
      const SnackBar(
        backgroundColor: CoresSmartemia.sucesso,
        content: Text('Pagamento confirmado! Acesso liberado.'),
      ),
    );
    await widget.aoAtualizar();
  }

  Future<void> _cancelarPlano() async {
    final confirmado = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(20)),
        title: const Text('Cancelar plano?'),
        content: const Text(
          'Seu acesso à academia será encerrado e as mensalidades em aberto '
          'serão canceladas. Você pode assinar de novo quando quiser.',
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx, false),
            child: const Text('Manter plano'),
          ),
          FilledButton(
            style: FilledButton.styleFrom(
              backgroundColor: CoresSmartemia.alerta,
              minimumSize: const Size(0, 44),
            ),
            onPressed: () => Navigator.pop(ctx, true),
            child: const Text('Cancelar plano'),
          ),
        ],
      ),
    );

    if (confirmado != true) return;

    setState(() => _ocupado = true);
    try {
      await ApiClient.instancia.cancelarMinhaAssinatura();
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Plano cancelado. Sentiremos sua falta!')),
      );
      await widget.aoAtualizar();
    } on ApiException catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context)
          .showSnackBar(SnackBar(content: Text(e.mensagem)));
    } finally {
      if (mounted) setState(() => _ocupado = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final pendentes = _mensalidades
        .where((m) => m['status'] == 'Aberta' || m['status'] == 'Vencida')
        .toList();
    final temPlano = widget.perfil['planoAtual'] != null;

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
                  'Financeiro',
                  style: TextStyle(fontSize: 24, fontWeight: FontWeight.bold),
                ),
                const SizedBox(height: 14),
                _resumo(pendentes),
                const SizedBox(height: 14),
                if (temPlano) ...[_meuPlano(), const SizedBox(height: 18)],
                if (_mensalidades.isEmpty)
                  Card(
                    child: Padding(
                      padding: const EdgeInsets.all(20),
                      child: Column(
                        children: [
                          const Text('Nenhuma mensalidade por aqui ainda.'),
                          const SizedBox(height: 12),
                          FilledButton(
                            onPressed: () async {
                              await Navigator.of(context).push(
                                MaterialPageRoute(
                                  builder: (_) => const TelaPlanos(),
                                ),
                              );
                              await widget.aoAtualizar();
                            },
                            child: const Text('Assinar um plano'),
                          ),
                        ],
                      ),
                    ),
                  )
                else ...[
                  const Text(
                    'Mensalidades',
                    style: TextStyle(fontSize: 16, fontWeight: FontWeight.w700),
                  ),
                  const SizedBox(height: 10),
                  ..._mensalidades.map(_cartaoMensalidade),
                ],
              ],
            ),
          ),
        ),
      ),
    );
  }

  Widget _meuPlano() {
    final preco = (widget.perfil['precoMensal'] as num?)?.toDouble();
    final freq = widget.perfil['acessosPorSemana'] as int?;
    final status = widget.perfil['statusAssinatura'] as String?;

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                const Icon(Icons.card_membership, color: CoresSmartemia.azul),
                const SizedBox(width: 8),
                const Text(
                  'Meu plano',
                  style: TextStyle(fontWeight: FontWeight.w700),
                ),
                const Spacer(),
                Text(
                  switch (status) {
                    'AguardandoPagamento' => 'Aguardando pagamento',
                    _ => status ?? '',
                  },
                  style: TextStyle(
                    color: status == 'Ativa'
                        ? CoresSmartemia.sucesso
                        : CoresSmartemia.alerta,
                    fontWeight: FontWeight.w700,
                    fontSize: 13,
                  ),
                ),
              ],
            ),
            const SizedBox(height: 8),
            Text(
              '${widget.perfil['planoAtual']}'
              '${preco != null ? ' — R\$ ${preco.toStringAsFixed(2).replaceAll('.', ',')}/mês' : ''}',
              style: const TextStyle(fontSize: 16, fontWeight: FontWeight.w600),
            ),
            Text(
              freq != null
                  ? '$freq treino(s) por semana'
                  : 'Treinos ilimitados, todos os dias',
              style: TextStyle(color: Colors.grey.shade600, fontSize: 13),
            ),
            if (widget.perfil['amigoTreino'] == true)
              Row(
                children: [
                  const Icon(
                    Icons.group_add_outlined,
                    size: 16,
                    color: CoresSmartemia.laranja,
                  ),
                  const SizedBox(width: 4),
                  Text(
                    'Inclui Amigo do Treino: traga um convidado',
                    style: TextStyle(color: Colors.grey.shade700, fontSize: 13),
                  ),
                ],
              ),
            const SizedBox(height: 10),
            Align(
              alignment: Alignment.centerRight,
              child: TextButton.icon(
                onPressed: _ocupado ? null : _cancelarPlano,
                style: TextButton.styleFrom(
                  foregroundColor: CoresSmartemia.alerta,
                ),
                icon: const Icon(Icons.cancel_outlined, size: 18),
                label: const Text('Cancelar plano'),
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _resumo(List<Map<String, dynamic>> pendentes) {
    final emDia = pendentes.isEmpty;
    final cor = emDia ? CoresSmartemia.sucesso : CoresSmartemia.atencao;

    return Container(
      padding: const EdgeInsets.all(18),
      decoration: BoxDecoration(
        gradient: CoresSmartemia.gradienteMarca,
        borderRadius: BorderRadius.circular(18),
      ),
      child: Row(
        children: [
          Container(
            padding: const EdgeInsets.all(10),
            decoration: BoxDecoration(
              color: cor.withValues(alpha: .2),
              shape: BoxShape.circle,
            ),
            child: Icon(emDia ? Icons.verified : Icons.schedule, color: cor),
          ),
          const SizedBox(width: 14),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  emDia ? 'Tudo em dia!' : 'Pagamento pendente',
                  style: const TextStyle(
                    color: Colors.white,
                    fontSize: 17,
                    fontWeight: FontWeight.bold,
                  ),
                ),
                Text(
                  emDia
                      ? 'Seu acesso à academia está liberado.'
                      : '${pendentes.length} mensalidade(s) aguardando pagamento.',
                  style: const TextStyle(color: Colors.white70, fontSize: 13),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _cartaoMensalidade(Map<String, dynamic> m) {
    final status = m['status'] as String;
    final vencimento = DateTime.parse(m['vencimento'] as String);
    final valor = (m['valor'] as num).toDouble();
    final competencia = DateTime.parse(m['competencia'] as String);
    final pendente = status == 'Aberta' || status == 'Vencida';

    const meses = [
      'jan',
      'fev',
      'mar',
      'abr',
      'mai',
      'jun',
      'jul',
      'ago',
      'set',
      'out',
      'nov',
      'dez',
    ];

    final (cor, rotulo) = switch (status) {
      'Paga' => (CoresSmartemia.sucesso, 'Paga'),
      'Vencida' => (CoresSmartemia.alerta, 'Vencida'),
      'Aberta' => (CoresSmartemia.atencao, 'Em aberto'),
      _ => (Colors.grey, status),
    };

    return Container(
      margin: const EdgeInsets.only(bottom: 10),
      child: Card(
        child: Padding(
          padding: const EdgeInsets.all(14),
          child: Row(
            children: [
              Container(
                width: 52,
                height: 52,
                decoration: BoxDecoration(
                  color: CoresSmartemia.azul.withValues(alpha: .07),
                  borderRadius: BorderRadius.circular(12),
                ),
                child: Column(
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    Text(
                      meses[competencia.month - 1].toUpperCase(),
                      style: const TextStyle(
                        fontSize: 11,
                        fontWeight: FontWeight.w800,
                        color: CoresSmartemia.azul,
                      ),
                    ),
                    Text(
                      '${competencia.year}',
                      style: TextStyle(
                        fontSize: 11,
                        color: Colors.grey.shade600,
                      ),
                    ),
                  ],
                ),
              ),
              const SizedBox(width: 12),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      'R\$ ${valor.toStringAsFixed(2).replaceAll('.', ',')}',
                      style: const TextStyle(
                        fontSize: 16,
                        fontWeight: FontWeight.bold,
                      ),
                    ),
                    Text(
                      'Venc. ${vencimento.day.toString().padLeft(2, '0')}/${vencimento.month.toString().padLeft(2, '0')}',
                      style: TextStyle(
                        color: Colors.grey.shade600,
                        fontSize: 13,
                      ),
                    ),
                    Row(
                      children: [
                        Container(
                          width: 7,
                          height: 7,
                          decoration: BoxDecoration(
                            color: cor,
                            shape: BoxShape.circle,
                          ),
                        ),
                        const SizedBox(width: 5),
                        Text(
                          rotulo,
                          style: TextStyle(
                            color: cor,
                            fontSize: 12,
                            fontWeight: FontWeight.w700,
                          ),
                        ),
                      ],
                    ),
                  ],
                ),
              ),
              if (pendente)
                FilledButton(
                  onPressed: _ocupado ? null : () => _abrirPagamento(m),
                  style: FilledButton.styleFrom(
                    backgroundColor: CoresSmartemia.laranja,
                    minimumSize: const Size(0, 42),
                    padding: const EdgeInsets.symmetric(horizontal: 16),
                  ),
                  child: const Text('Pagar'),
                ),
            ],
          ),
        ),
      ),
    );
  }
}
