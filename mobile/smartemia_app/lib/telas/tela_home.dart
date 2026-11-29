import 'package:flutter/material.dart';

import '../api/api_client.dart';
import '../tema.dart';
import 'abas/aba_carteirinha.dart';
import 'abas/aba_financeiro.dart';
import 'abas/aba_frequencia.dart';
import 'tela_inicio.dart';

class TelaHome extends StatefulWidget {
  const TelaHome({super.key, this.abaInicial = 0});

  final int abaInicial;

  @override
  State<TelaHome> createState() => _TelaHomeState();
}

class _TelaHomeState extends State<TelaHome> {
  late int _aba = widget.abaInicial.clamp(0, 2);
  Map<String, dynamic>? _perfil;
  List<DateTime> _frequencia = [];
  String? _erro;

  @override
  void initState() {
    super.initState();
    _carregar();
  }

  Future<void> _carregar() async {
    try {
      final perfil = await ApiClient.instancia.meuPerfil();
      final frequencia = await ApiClient.instancia.minhaFrequencia();
      if (!mounted) return;
      setState(() {
        _perfil = perfil;
        _frequencia = frequencia;
        _erro = null;
      });
    } on ApiException catch (e) {
      if (mounted) setState(() => _erro = e.mensagem);
    } catch (_) {
      if (mounted) {
        setState(() => _erro = 'Não foi possível conectar ao servidor.');
      }
    }
  }

  Future<void> _sair() async {
    await ApiClient.instancia.sair();
    if (!mounted) return;
    Navigator.of(context).pushAndRemoveUntil(
      MaterialPageRoute(builder: (_) => const TelaInicio()),
      (_) => false,
    );
  }

  @override
  Widget build(BuildContext context) {
    final Widget corpo;

    if (_erro != null) {
      corpo = _telaErro();
    } else if (_perfil == null) {
      corpo = const Center(child: CircularProgressIndicator());
    } else {
      corpo = switch (_aba) {
        0 => AbaCarteirinha(
          perfil: _perfil!,
          aoAtualizar: _carregar,
          aoSair: _sair,
          aoIrParaFinanceiro: () => setState(() => _aba = 2),
        ),
        1 => AbaFrequencia(
          diasTreinados: _frequencia,
          metaSemanal: _perfil!['acessosPorSemana'] as int?,
          aoAtualizar: _carregar,
        ),
        _ => AbaFinanceiro(perfil: _perfil!, aoAtualizar: _carregar),
      };
    }

    return Scaffold(
      body: corpo,
      bottomNavigationBar: NavigationBar(
        selectedIndex: _aba,
        onDestinationSelected: (i) => setState(() => _aba = i),
        destinations: const [
          NavigationDestination(
            icon: Icon(Icons.qr_code_2_outlined),
            selectedIcon: Icon(Icons.qr_code_2, color: CoresSmartemia.azul),
            label: 'Carteirinha',
          ),
          NavigationDestination(
            icon: Icon(Icons.calendar_month_outlined),
            selectedIcon: Icon(
              Icons.calendar_month,
              color: CoresSmartemia.azul,
            ),
            label: 'Frequência',
          ),
          NavigationDestination(
            icon: Icon(Icons.receipt_long_outlined),
            selectedIcon: Icon(Icons.receipt_long, color: CoresSmartemia.azul),
            label: 'Financeiro',
          ),
        ],
      ),
    );
  }

  Widget _telaErro() {
    return Center(
      child: Padding(
        padding: const EdgeInsets.all(32),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            const Icon(Icons.wifi_off, size: 56, color: Colors.grey),
            const SizedBox(height: 12),
            Text(_erro!, textAlign: TextAlign.center),
            const SizedBox(height: 16),
            FilledButton.icon(
              onPressed: _carregar,
              icon: const Icon(Icons.refresh),
              label: const Text('Tentar novamente'),
            ),
            TextButton(onPressed: _sair, child: const Text('Sair da conta')),
          ],
        ),
      ),
    );
  }
}
