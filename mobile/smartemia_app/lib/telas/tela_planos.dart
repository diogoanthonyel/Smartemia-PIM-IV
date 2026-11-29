import 'package:flutter/material.dart';

import '../api/api_client.dart';
import '../tema.dart';
import 'tela_pagamento.dart';

class TelaPlanos extends StatefulWidget {
  const TelaPlanos({super.key});

  @override
  State<TelaPlanos> createState() => _TelaPlanosState();
}

class _TelaPlanosState extends State<TelaPlanos> {
  List<dynamic>? _planos;
  String? _erro;
  bool _assinando = false;

  @override
  void initState() {
    super.initState();
    _carregar();
  }

  Future<void> _carregar() async {
    try {
      final planos = await ApiClient.instancia.planos();
      setState(() => _planos = planos);
    } catch (_) {
      setState(() => _erro = 'Não foi possível carregar os planos.');
    }
  }

  Future<void> _assinar(Map<String, dynamic> plano) async {
    final preco = (plano['precoMensal'] as num).toDouble();

    final confirmado = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(20)),
        title: Text('Assinar ${plano['nome']}?'),
        content: Text(
          'O plano só é ativado após o pagamento da primeira mensalidade de '
          'R\$ ${preco.toStringAsFixed(2).replaceAll('.', ',')}, '
          'feito agora pelo app (Pix ou cartão de crédito).',
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx, false),
            child: const Text('Voltar'),
          ),
          FilledButton(
            onPressed: () => Navigator.pop(ctx, true),
            child: const Text('Assinar'),
          ),
        ],
      ),
    );

    if (confirmado != true) return;

    setState(() => _assinando = true);
    try {
      await ApiClient.instancia.assinar(plano['id'] as int);

      final perfil = await ApiClient.instancia.meuPerfil();
      final pendente = (perfil['mensalidades'] as List<dynamic>? ?? [])
          .cast<Map<String, dynamic>>()
          .where((m) => m['status'] == 'Aberta' || m['status'] == 'Vencida')
          .firstOrNull;

      if (!mounted) return;

      bool? pago;
      if (pendente != null) {
        pago = await Navigator.of(context).push<bool>(
          MaterialPageRoute(
            builder: (_) => TelaPagamento(
              mensalidadeId: pendente['id'] as int,
              valor: (pendente['valor'] as num).toDouble(),
            ),
          ),
        );
      }

      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          backgroundColor: pago == true
              ? CoresSmartemia.sucesso
              : CoresSmartemia.atencao,
          content: Text(
            pago == true
                ? 'Pagamento confirmado! Plano ativado — bom treino.'
                : 'Plano reservado. Pague a primeira mensalidade na aba '
                      'Financeiro para liberar a catraca.',
          ),
        ),
      );
      Navigator.of(context).pop();
    } on ApiException catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context)
          .showSnackBar(SnackBar(content: Text(e.mensagem)));
    } finally {
      if (mounted) setState(() => _assinando = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: CoresSmartemia.fundo,
      appBar: AppBar(
        title: const Text('Escolha seu plano'),
        flexibleSpace: Container(
          decoration: const BoxDecoration(
            gradient: CoresSmartemia.gradienteMarca,
          ),
        ),
      ),
      body: _erro != null
          ? Center(child: Text(_erro!))
          : _planos == null
          ? const Center(child: CircularProgressIndicator())
          : Center(
              child: ConstrainedBox(
                constraints: const BoxConstraints(maxWidth: 430),
                child: ListView(
                  padding: const EdgeInsets.all(20),
                  children: [
                    Text(
                      'Escolha quantas vezes por semana você quer treinar — '
                      'a catraca conhece o seu plano.',
                      style: TextStyle(color: Colors.grey.shade700),
                    ),
                    const SizedBox(height: 16),
                    ..._planos!.map(
                      (p) => _cartaoPlano(p as Map<String, dynamic>),
                    ),
                  ],
                ),
              ),
            ),
    );
  }

  Widget _cartaoPlano(Map<String, dynamic> plano) {
    final preco = (plano['precoMensal'] as num).toDouble();
    final frequencia = plano['acessosPorSemana'] as int?;
    final destaque = frequencia == null;

    return Container(
      margin: const EdgeInsets.only(bottom: 14),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(18),
        border: Border.all(
          color: destaque
              ? CoresSmartemia.laranja
              : Colors.black.withValues(alpha: .06),
          width: destaque ? 2 : 1,
        ),
      ),
      child: Padding(
        padding: const EdgeInsets.all(18),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Text(
                  plano['nome'] as String,
                  style: const TextStyle(
                    fontSize: 18,
                    fontWeight: FontWeight.bold,
                  ),
                ),
                const Spacer(),
                if (destaque)
                  Container(
                    padding: const EdgeInsets.symmetric(
                      horizontal: 10,
                      vertical: 4,
                    ),
                    decoration: BoxDecoration(
                      color: CoresSmartemia.laranja,
                      borderRadius: BorderRadius.circular(20),
                    ),
                    child: const Text(
                      'MAIS POPULAR',
                      style: TextStyle(
                        color: Colors.white,
                        fontSize: 10,
                        fontWeight: FontWeight.w800,
                      ),
                    ),
                  ),
              ],
            ),
            const SizedBox(height: 4),
            Text(
              plano['descricao'] as String? ?? '',
              style: TextStyle(color: Colors.grey.shade600),
            ),
            if (plano['permiteAmigoTreino'] == true) ...[
              const SizedBox(height: 6),
              Row(
                children: [
                  const Icon(
                    Icons.group_add_outlined,
                    size: 18,
                    color: CoresSmartemia.laranja,
                  ),
                  const SizedBox(width: 6),
                  Text(
                    'Amigo do Treino: traga um convidado por treino',
                    style: TextStyle(
                      color: Colors.grey.shade800,
                      fontSize: 13,
                      fontWeight: FontWeight.w600,
                    ),
                  ),
                ],
              ),
            ],
            const SizedBox(height: 12),
            Row(
              crossAxisAlignment: CrossAxisAlignment.end,
              children: [
                Text(
                  'R\$ ${preco.toStringAsFixed(2).replaceAll('.', ',')}',
                  style: const TextStyle(
                    fontSize: 28,
                    fontWeight: FontWeight.w800,
                    color: CoresSmartemia.azul,
                  ),
                ),
                Padding(
                  padding: const EdgeInsets.only(bottom: 4, left: 4),
                  child: Text(
                    '/mês',
                    style: TextStyle(color: Colors.grey.shade600),
                  ),
                ),
                const Spacer(),
                Chip(
                  label: Text(
                    frequencia != null
                        ? '${frequencia}x por semana'
                        : 'Todos os dias',
                  ),
                  labelStyle: const TextStyle(fontSize: 12),
                  visualDensity: VisualDensity.compact,
                ),
              ],
            ),
            const SizedBox(height: 12),
            FilledButton(
              onPressed: _assinando ? null : () => _assinar(plano),
              style: destaque
                  ? FilledButton.styleFrom(
                      backgroundColor: CoresSmartemia.laranja,
                    )
                  : null,
              child: const Text('Assinar este plano'),
            ),
          ],
        ),
      ),
    );
  }
}
