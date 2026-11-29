import 'package:flutter/material.dart';
import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';

import '../academia.dart';
import '../api/api_client.dart';
import '../tema.dart';
import 'tela_home.dart';
import 'tela_login.dart';
import 'tela_registro.dart';

class TelaInicio extends StatefulWidget {
  const TelaInicio({super.key});

  @override
  State<TelaInicio> createState() => _TelaInicioState();
}

class _TelaInicioState extends State<TelaInicio> {
  List<dynamic>? _planos;

  @override
  void initState() {
    super.initState();
    _carregarPlanos();
  }

  Future<void> _carregarPlanos() async {
    try {
      final planos = await ApiClient.instancia.planos();
      if (mounted) setState(() => _planos = planos);
    } catch (_) {
    }
  }

  void _abrirAreaDoAluno() {
    final destino = ApiClient.instancia.autenticado
        ? const TelaHome()
        : const TelaLogin();
    Navigator.of(context).push(MaterialPageRoute(builder: (_) => destino));
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: CoresSmartemia.fundo,
      body: Center(
        child: ConstrainedBox(
          constraints: const BoxConstraints(maxWidth: 480),
          child: ListView(
            padding: EdgeInsets.zero,
            children: [
              _hero(context),
              Padding(
                padding: const EdgeInsets.all(20),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    _secao('Quem somos'),
                    Card(
                      child: Padding(
                        padding: const EdgeInsets.all(16),
                        child: Text(
                          Academia.sobre,
                          style: TextStyle(
                            height: 1.5,
                            color: Colors.grey.shade800,
                          ),
                        ),
                      ),
                    ),
                    const SizedBox(height: 20),
                    _galeria(),
                    const SizedBox(height: 20),
                    _secao('Estrutura'),
                    ...Academia.estrutura.map(
                      (e) => _linhaEstrutura(e.$1, e.$2),
                    ),
                    const SizedBox(height: 20),
                    _secao('Horários de funcionamento'),
                    Card(
                      child: Padding(
                        padding: const EdgeInsets.all(16),
                        child: Column(
                          children: Academia.horarios
                              .map(
                                (h) => Padding(
                                  padding: const EdgeInsets.symmetric(
                                    vertical: 4,
                                  ),
                                  child: Row(
                                    children: [
                                      const Icon(
                                        Icons.schedule,
                                        size: 18,
                                        color: CoresSmartemia.laranja,
                                      ),
                                      const SizedBox(width: 10),
                                      Expanded(
                                        child: Text(
                                          h.$1,
                                          style: const TextStyle(
                                            fontWeight: FontWeight.w600,
                                          ),
                                        ),
                                      ),
                                      Text(
                                        h.$2,
                                        style: TextStyle(
                                          color: Colors.grey.shade700,
                                        ),
                                      ),
                                    ],
                                  ),
                                ),
                              )
                              .toList(),
                        ),
                      ),
                    ),
                    const SizedBox(height: 20),
                    if (_planos != null && _planos!.isNotEmpty) ...[
                      _secao('Planos'),
                      _cartaoPlanos(),
                      const SizedBox(height: 20),
                    ],
                    _secao('Onde estamos'),
                    _mapa(),
                    const SizedBox(height: 10),
                    Card(
                      child: ListTile(
                        leading: const Icon(
                          Icons.place,
                          color: CoresSmartemia.alerta,
                        ),
                        title: Text(Academia.endereco),
                        subtitle: Text(
                          '${Academia.telefone}  ·  ${Academia.instagram}',
                        ),
                      ),
                    ),
                    const SizedBox(height: 24),
                    FilledButton.icon(
                      onPressed: _abrirAreaDoAluno,
                      icon: const Icon(Icons.qr_code_2),
                      label: const Text('Área do aluno'),
                    ),
                    const SizedBox(height: 8),
                    OutlinedButton.icon(
                      onPressed: () => Navigator.of(context).push(
                        MaterialPageRoute(builder: (_) => const TelaRegistro()),
                      ),
                      style: OutlinedButton.styleFrom(
                        minimumSize: const Size.fromHeight(50),
                        side: const BorderSide(color: CoresSmartemia.laranja),
                        foregroundColor: CoresSmartemia.azul,
                        shape: RoundedRectangleBorder(
                          borderRadius: BorderRadius.circular(12),
                        ),
                      ),
                      icon: const Icon(Icons.person_add_alt),
                      label: const Text('Ainda não é aluno? Cadastre-se'),
                    ),
                    const SizedBox(height: 12),
                    Center(
                      child: Text(
                        Academia.poweredBy,
                        style: TextStyle(
                          color: Colors.grey.shade500,
                          fontSize: 12,
                        ),
                      ),
                    ),
                    const SizedBox(height: 12),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _hero(BuildContext context) {
    return Container(

      decoration: const BoxDecoration(
        image: DecorationImage(
          image: AssetImage('assets/imagens/hero.jpg'),
          fit: BoxFit.cover,
        ),
      ),
      child: Container(
        padding: const EdgeInsets.fromLTRB(24, 64, 24, 32),
        decoration: BoxDecoration(
          gradient: LinearGradient(
            begin: Alignment.topCenter,
            end: Alignment.bottomCenter,
            colors: [
              CoresSmartemia.azulMarinho.withValues(alpha: .82),
              CoresSmartemia.azul.withValues(alpha: .88),
            ],
          ),
        ),
        child: _conteudoHero(),
      ),
    );
  }

  Widget _conteudoHero() {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Row(
          children: [
            Container(
              padding: const EdgeInsets.all(10),
              decoration: BoxDecoration(
                color: Colors.white.withValues(alpha: .12),
                borderRadius: BorderRadius.circular(14),
              ),
              child: const Icon(
                Icons.fitness_center,
                color: CoresSmartemia.laranja,
                size: 28,
              ),
            ),
            const Spacer(),
            TextButton.icon(
              onPressed: _abrirAreaDoAluno,
              style: TextButton.styleFrom(foregroundColor: Colors.white),
              icon: const Icon(Icons.login, size: 18),
              label: const Text('Entrar'),
            ),
          ],
        ),
        const SizedBox(height: 20),
        const Text(
          Academia.nome,
          style: TextStyle(
            color: Colors.white,
            fontSize: 30,
            fontWeight: FontWeight.w800,
          ),
        ),
        const SizedBox(height: 4),
        const Text(
          Academia.slogan,
          style: TextStyle(color: Colors.white70, fontSize: 15),
        ),
        const SizedBox(height: 16),
        Container(
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
          decoration: BoxDecoration(
            color: CoresSmartemia.laranja.withValues(alpha: .15),
            borderRadius: BorderRadius.circular(20),
            border: Border.all(color: CoresSmartemia.laranja),
          ),
          child: const Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              Icon(Icons.qr_code_2, color: Colors.white, size: 14),
              SizedBox(width: 6),
              Flexible(
                child: Text(
                  'Entrada por QR Code — sem carteirinha, sem fila',
                  style: TextStyle(color: Colors.white, fontSize: 12),
                ),
              ),
            ],
          ),
        ),
      ],
    );
  }

  Widget _galeria() {
    Widget foto(String arquivo, String legenda) => Expanded(
      child: ClipRRect(
        borderRadius: BorderRadius.circular(14),
        child: Stack(
          fit: StackFit.passthrough,
          children: [
            Image.asset(arquivo, height: 130, fit: BoxFit.cover),
            Positioned(
              left: 0,
              right: 0,
              bottom: 0,
              child: Container(
                padding: const EdgeInsets.symmetric(
                  horizontal: 10,
                  vertical: 6,
                ),
                color: CoresSmartemia.azulMarinho.withValues(alpha: .65),
                child: Text(
                  legenda,
                  style: const TextStyle(
                    color: Colors.white,
                    fontSize: 12,
                    fontWeight: FontWeight.w600,
                  ),
                ),
              ),
            ),
          ],
        ),
      ),
    );

    return Row(
      children: [
        foto('assets/imagens/musculacao.jpg', 'Musculação'),
        const SizedBox(width: 10),
        foto('assets/imagens/cardio.jpg', 'Cardio'),
      ],
    );
  }

  Widget _secao(String titulo) => Padding(
    padding: const EdgeInsets.only(bottom: 10),
    child: Text(
      titulo,
      style: const TextStyle(fontSize: 17, fontWeight: FontWeight.w800),
    ),
  );

  Widget _linhaEstrutura(String titulo, String detalhe) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 8),
      child: Card(
        child: ListTile(
          leading: const Icon(
            Icons.check_circle,
            color: CoresSmartemia.laranja,
          ),
          title: Text(
            titulo,
            style: const TextStyle(fontWeight: FontWeight.w600),
          ),
          subtitle: Text(detalhe),
          dense: true,
        ),
      ),
    );
  }

  Widget _cartaoPlanos() {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          children: [
            ..._planos!.map((p) {
              final preco = (p['precoMensal'] as num).toDouble();
              final freq = p['acessosPorSemana'] as int?;
              return Padding(
                padding: const EdgeInsets.symmetric(vertical: 6),
                child: Row(
                  children: [
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            p['nome'] as String,
                            style: const TextStyle(fontWeight: FontWeight.w700),
                          ),
                          Text(
                            freq != null
                                ? '$freq treino(s) por semana'
                                : 'Treinos ilimitados',
                            style: TextStyle(
                              color: Colors.grey.shade600,
                              fontSize: 13,
                            ),
                          ),
                        ],
                      ),
                    ),
                    Text(
                      'R\$ ${preco.toStringAsFixed(2).replaceAll('.', ',')}/mês',
                      style: const TextStyle(
                        fontWeight: FontWeight.w800,
                        color: CoresSmartemia.azul,
                      ),
                    ),
                  ],
                ),
              );
            }),
            const Divider(),
            Text(
              'Assine direto pelo app na Área do aluno.',
              style: TextStyle(color: Colors.grey.shade600, fontSize: 13),
            ),
          ],
        ),
      ),
    );
  }

  Widget _mapa() {
    const local = LatLng(Academia.latitude, Academia.longitude);

    return ClipRRect(
      borderRadius: BorderRadius.circular(16),
      child: SizedBox(
        height: 200,
        child: FlutterMap(
          options: const MapOptions(
            initialCenter: local,
            initialZoom: 15,
            interactionOptions: InteractionOptions(
              flags: InteractiveFlag.pinchZoom | InteractiveFlag.drag,
            ),
          ),
          children: [
            TileLayer(
              urlTemplate: 'https://tile.openstreetmap.org/{z}/{x}/{y}.png',
              userAgentPackageName: 'br.com.smartemia.smartemia_app',
            ),
            const MarkerLayer(
              markers: [
                Marker(
                  point: local,
                  width: 46,
                  height: 46,
                  child: Icon(
                    Icons.location_on,
                    color: CoresSmartemia.alerta,
                    size: 46,
                  ),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}
