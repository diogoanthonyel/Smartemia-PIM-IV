import 'package:flutter/material.dart';
import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';
import 'package:url_launcher/url_launcher.dart';

import 'tela_cadastro_academia.dart';
import 'tema.dart';

const _urlPainelAcademias = String.fromEnvironment(
  'PORTAL_URL',
  defaultValue: 'http://localhost:5100',
);

class _Cliente {
  const _Cliente(this.nome, this.cidade, this.alunos, this.lat, this.lng);
  final String nome;
  final String cidade;
  final int alunos;
  final double lat;
  final double lng;
}

const _clientes = [
  _Cliente('Academia Pulso', 'Araçatuba/SP', 1240, -21.2089, -50.4328),
  _Cliente('PowerHouse Gym', 'São Paulo/SP', 4830, -23.5505, -46.6333),
  _Cliente('Corpo & Forma', 'Campinas/SP', 2180, -22.9099, -47.0626),
  _Cliente('Academia Ritmo', 'Curitiba/PR', 1575, -25.4284, -49.2733),
  _Cliente('Forte BH', 'Belo Horizonte/MG', 2090, -19.9167, -43.9345),
  _Cliente('Studio Vida Leve', 'Goiânia/GO', 640, -16.6869, -49.2648),
];

const _vantagens = [
  (Icons.lock_person_outlined, 'Bloqueio automático', 'Mensalidade atrasou além da tolerância? A catraca fecha sozinha — e reabre no instante do pagamento.'),
  (Icons.smartphone_outlined, 'App com a marca da academia', 'Cada academia ganha um app próprio: QR Code de acesso, planos, pagamento por Pix e calendário de frequência.'),
  (Icons.insert_chart_outlined, 'Painel em tempo real', 'O gestor vê quem está dentro agora, o fluxo por hora e todo o histórico de passagens.'),
  (Icons.cloud_outlined, 'Nasce na nuvem', 'Sem servidor na recepção: API, banco e painel rodam em containers na nuvem, com atualização contínua.'),
];

const _curiosidades = [
  ('−73%', 'de inadimplência média nas academias após 3 meses de bloqueio automático*'),
  ('< 1s', 'entre a leitura do QR Code e a liberação do giro da catraca'),
  ('12 mil+', 'passagens registradas pela plataforma todos os dias*'),
  ('0 papel', 'nenhuma carteirinha impressa: o acesso vive no celular do aluno'),
];

class TelaVitrine extends StatelessWidget {
  const TelaVitrine({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Center(
        child: ConstrainedBox(
          constraints: const BoxConstraints(maxWidth: 480),
          child: ListView(
            padding: EdgeInsets.zero,
            children: [
              _hero(),
              Padding(
                padding: const EdgeInsets.all(20),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    _secao('Nossa solução'),
                    ..._vantagens.map(_cartaoVantagem),
                    const SizedBox(height: 22),
                    _secao('Quem usa a Smartemia hoje'),
                    _mapaClientes(),
                    const SizedBox(height: 12),
                    ..._clientes.map(_linhaCliente),
                    const SizedBox(height: 22),
                    _secao('Em números'),
                    _grelhaCuriosidades(),
                    const SizedBox(height: 6),
                    Text('* números do ambiente de demonstração.',
                        style:
                            TextStyle(color: Colors.grey.shade500, fontSize: 11)),
                    const SizedBox(height: 22),
                    _chamadaFinal(context),
                    const SizedBox(height: 16),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _hero() {
    return Container(
      padding: const EdgeInsets.fromLTRB(24, 56, 24, 36),
      decoration: const BoxDecoration(gradient: CoresSmartemia.gradienteMarca),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Container(
                padding: const EdgeInsets.all(12),
                decoration: BoxDecoration(
                  color: Colors.white.withValues(alpha: .12),
                  borderRadius: BorderRadius.circular(16),
                  border: Border.all(color: Colors.white24),
                ),
                child: const Icon(Icons.sensors,
                    color: CoresSmartemia.teal, size: 34),
              ),
              const Spacer(),

              TextButton.icon(
                onPressed: () => launchUrl(Uri.parse(_urlPainelAcademias),
                    mode: LaunchMode.externalApplication),
                style: TextButton.styleFrom(foregroundColor: Colors.white),
                icon: const Icon(Icons.login, size: 18),
                label: const Text('Entrar (academias)'),
              ),
            ],
          ),
          const SizedBox(height: 18),
          const Text('Smartemia',
              style: TextStyle(
                  color: Colors.white,
                  fontSize: 34,
                  fontWeight: FontWeight.w800)),
          const SizedBox(height: 6),
          const Text(
            'A catraca inteligente que cuida da\nsua academia sozinha.',
            style: TextStyle(color: Colors.white70, fontSize: 16, height: 1.4),
          ),
          const SizedBox(height: 18),
          Builder(
            builder: (context) => FilledButton.icon(
              style: FilledButton.styleFrom(
                  backgroundColor: CoresSmartemia.teal,
                  minimumSize: const Size.fromHeight(48)),
              onPressed: () => Navigator.of(context).push(
                MaterialPageRoute(builder: (_) => const TelaCadastroAcademia()),
              ),
              icon: const Icon(Icons.storefront_outlined),
              label: const Text('Cadastre sua academia'),
            ),
          ),
          const SizedBox(height: 14),
          Wrap(
            spacing: 8,
            runSpacing: 8,
            children: ['Catraca QR Code', 'App do aluno', 'Painel do gestor']
                .map((t) => Container(
                      padding: const EdgeInsets.symmetric(
                          horizontal: 12, vertical: 6),
                      decoration: BoxDecoration(
                        color: CoresSmartemia.teal.withValues(alpha: .15),
                        borderRadius: BorderRadius.circular(20),
                        border: Border.all(color: CoresSmartemia.teal),
                      ),
                      child: Text(t,
                          style: const TextStyle(
                              color: Colors.white, fontSize: 12)),
                    ))
                .toList(),
          ),
        ],
      ),
    );
  }

  Widget _secao(String titulo) => Padding(
        padding: const EdgeInsets.only(bottom: 12),
        child: Text(titulo,
            style: const TextStyle(fontSize: 18, fontWeight: FontWeight.w800)),
      );

  Widget _cartaoVantagem((IconData, String, String) item) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 10),
      child: Card(
        child: Padding(
          padding: const EdgeInsets.all(14),
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Icon(item.$1, size: 28, color: CoresSmartemia.azul),
              const SizedBox(width: 12),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(item.$2,
                        style: const TextStyle(fontWeight: FontWeight.w700)),
                    const SizedBox(height: 2),
                    Text(item.$3,
                        style: TextStyle(
                            color: Colors.grey.shade700,
                            fontSize: 13,
                            height: 1.4)),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _mapaClientes() {
    return ClipRRect(
      borderRadius: BorderRadius.circular(16),
      child: SizedBox(
        height: 300,
        child: FlutterMap(
          options: const MapOptions(
            initialCenter: LatLng(-20.5, -48.5),
            initialZoom: 4.2,
            interactionOptions:
                InteractionOptions(flags: InteractiveFlag.pinchZoom | InteractiveFlag.drag),
          ),
          children: [
            TileLayer(
              urlTemplate: 'https://tile.openstreetmap.org/{z}/{x}/{y}.png',
              userAgentPackageName: 'br.com.smartemia.smartemia_vitrine',
            ),
            MarkerLayer(
              markers: _clientes
                  .map((c) => Marker(
                        point: LatLng(c.lat, c.lng),
                        width: 34,
                        height: 34,
                        child: Tooltip(
                          message: '${c.nome} — ${c.cidade}',
                          child: const Icon(Icons.location_on,
                              color: CoresSmartemia.alerta, size: 34),
                        ),
                      ))
                  .toList(),
            ),
          ],
        ),
      ),
    );
  }

  Widget _linhaCliente(_Cliente c) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 8),
      child: Card(
        child: ListTile(
          leading: CircleAvatar(
            backgroundColor: CoresSmartemia.azul.withValues(alpha: .08),
            child: const Icon(Icons.fitness_center,
                color: CoresSmartemia.azul, size: 20),
          ),
          title: Text(c.nome,
              style: const TextStyle(fontWeight: FontWeight.w700)),
          subtitle: Text(c.cidade),
          trailing: Text('${c.alunos} alunos',
              style: const TextStyle(
                  color: CoresSmartemia.teal, fontWeight: FontWeight.w700)),
          dense: true,
        ),
      ),
    );
  }

  Widget _grelhaCuriosidades() {
    return GridView.count(
      crossAxisCount: 2,
      shrinkWrap: true,
      physics: const NeverScrollableScrollPhysics(),
      mainAxisSpacing: 10,
      crossAxisSpacing: 10,
      childAspectRatio: 1.5,
      children: _curiosidades
          .map((c) => Card(
                child: Padding(
                  padding: const EdgeInsets.all(12),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(c.$1,
                          style: const TextStyle(
                              fontSize: 24,
                              fontWeight: FontWeight.w800,
                              color: CoresSmartemia.azul)),
                      const SizedBox(height: 4),
                      Expanded(
                        child: Text(c.$2,
                            style: TextStyle(
                                color: Colors.grey.shade700,
                                fontSize: 11.5,
                                height: 1.3)),
                      ),
                    ],
                  ),
                ),
              ))
          .toList(),
    );
  }

  Widget _chamadaFinal(BuildContext context) {
    return Container(
      padding: const EdgeInsets.all(20),
      decoration: BoxDecoration(
        gradient: CoresSmartemia.gradienteMarca,
        borderRadius: BorderRadius.circular(18),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          const Text('Sua academia no piloto automático',
              style: TextStyle(
                  color: Colors.white,
                  fontSize: 18,
                  fontWeight: FontWeight.w800)),
          const SizedBox(height: 6),
          const Text(
            'Catraca, cobrança e app do aluno funcionando juntos desde o primeiro dia.',
            style: TextStyle(color: Colors.white70, fontSize: 13),
          ),
          const SizedBox(height: 14),
          FilledButton.icon(
            onPressed: () => Navigator.of(context).push(
              MaterialPageRoute(builder: (_) => const TelaCadastroAcademia()),
            ),
            icon: const Icon(Icons.storefront_outlined),
            label: const Text('Cadastrar minha academia'),
          ),
        ],
      ),
    );
  }
}
