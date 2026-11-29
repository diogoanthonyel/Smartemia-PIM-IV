import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:qr_flutter/qr_flutter.dart';

import '../../academia.dart';
import '../../api/api_client.dart';
import '../../comum/codigo_catraca.dart';
import '../../tema.dart';
import '../tela_planos.dart';

class AbaCarteirinha extends StatefulWidget {
  const AbaCarteirinha({
    super.key,
    required this.perfil,
    required this.aoAtualizar,
    required this.aoSair,
    required this.aoIrParaFinanceiro,
  });

  final Map<String, dynamic> perfil;
  final Future<void> Function() aoAtualizar;
  final Future<void> Function() aoSair;
  final VoidCallback aoIrParaFinanceiro;

  @override
  State<AbaCarteirinha> createState() => _AbaCarteirinhaState();
}

class _AbaCarteirinhaState extends State<AbaCarteirinha> {
  Timer? _relogio;
  bool _comAmigo = false;

  @override
  void initState() {
    super.initState();

    _relogio = Timer.periodic(
      const Duration(seconds: 1),
      (_) => setState(() {}),
    );
  }

  @override
  void dispose() {
    _relogio?.cancel();
    super.dispose();
  }

  bool get _temAmigoTreino =>
      widget.perfil['amigoTreino'] == true &&
      widget.perfil['statusAssinatura'] == 'Ativa';

  String get _conteudoQr => CodigoCatraca.gerarConteudo(
    widget.perfil['id'] as int,
    widget.perfil['qrToken'] as String,
    _temAmigoTreino && _comAmigo,
  );

  @override
  Widget build(BuildContext context) {
    final status = widget.perfil['statusAssinatura'] as String?;
    final primeiroNome = (widget.perfil['nome'] as String).split(' ').first;

    return Container(
      decoration: const BoxDecoration(gradient: CoresSmartemia.gradienteMarca),
      child: SafeArea(
        child: RefreshIndicator(
          onRefresh: widget.aoAtualizar,
          child: Center(
            child: ConstrainedBox(
              constraints: const BoxConstraints(maxWidth: 430),
              child: ListView(
                padding: const EdgeInsets.all(20),
                children: [
                  Row(
                    children: [
                      Expanded(
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(
                              'Olá, $primeiroNome',
                              style: const TextStyle(
                                color: Colors.white,
                                fontSize: 24,
                                fontWeight: FontWeight.bold,
                              ),
                            ),
                            const Text(
                              'Bom treino hoje!',
                              style: TextStyle(color: Colors.white70),
                            ),
                          ],
                        ),
                      ),
                      PopupMenuButton<String>(
                        tooltip: 'Minha conta',
                        icon: const Icon(
                          Icons.manage_accounts_outlined,
                          color: Colors.white70,
                        ),
                        onSelected: _executarAcaoConta,
                        itemBuilder: (_) => const [
                          PopupMenuItem(
                            value: 'renovar-qr',
                            child: ListTile(
                              leading: Icon(Icons.qr_code_2),
                              title: Text('Renovar carteirinha'),
                              dense: true,
                            ),
                          ),
                          PopupMenuItem(
                            value: 'alterar-senha',
                            child: ListTile(
                              leading: Icon(Icons.lock_outline),
                              title: Text('Alterar senha'),
                              dense: true,
                            ),
                          ),
                          PopupMenuItem(
                            value: 'sair',
                            child: ListTile(
                              leading: Icon(Icons.logout),
                              title: Text('Sair da conta'),
                              dense: true,
                            ),
                          ),
                        ],
                      ),
                    ],
                  ),
                  const SizedBox(height: 20),
                  if (status == 'Bloqueada') _avisoBloqueado(),
                  if (status == 'AguardandoPagamento') _avisoAguardandoPagamento(),
                  if (status == null) _avisoSemPlano(),
                  _carteirinha(status),
                  const SizedBox(height: 16),
                  Center(
                    child: Text(
                      'Aproxime o QR Code do leitor da catraca',
                      style: TextStyle(
                        color: Colors.white.withValues(alpha: .7),
                      ),
                    ),
                  ),
                ],
              ),
            ),
          ),
        ),
      ),
    );
  }

  Widget _carteirinha(String? status) {
    final plano = widget.perfil['planoAtual'] as String?;
    final amigoAtivo = _temAmigoTreino && _comAmigo;
    final segundos = CodigoCatraca.segundosRestantes();

    return Container(
      padding: const EdgeInsets.all(20),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(24),
        border: amigoAtivo
            ? Border.all(color: CoresSmartemia.laranja, width: 3)
            : null,
        boxShadow: [
          BoxShadow(
            color: Colors.black.withValues(alpha: .3),
            blurRadius: 24,
            offset: const Offset(0, 10),
          ),
        ],
      ),
      child: Column(
        children: [
          Row(
            children: [
              const Icon(
                Icons.fitness_center,
                color: CoresSmartemia.azul,
                size: 20,
              ),
              const SizedBox(width: 6),
              const Text(
                Academia.marca,
                style: TextStyle(
                  color: CoresSmartemia.azul,
                  fontWeight: FontWeight.w800,
                  letterSpacing: 2,
                ),
              ),
              const Spacer(),
              _seloStatus(status),
            ],
          ),
          const Divider(height: 28),
          QrImageView(
            data: _conteudoQr,
            size: 220,
            backgroundColor: Colors.white,
            eyeStyle: QrEyeStyle(
              eyeShape: QrEyeShape.circle,
              color: amigoAtivo ? CoresSmartemia.laranja : CoresSmartemia.azul,
            ),
            dataModuleStyle: const QrDataModuleStyle(
              dataModuleShape: QrDataModuleShape.circle,
              color: CoresSmartemia.azulMarinho,
            ),
          ),
          const SizedBox(height: 10),

          Row(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              const Icon(
                Icons.timer_outlined,
                size: 16,
                color: CoresSmartemia.azul,
              ),
              const SizedBox(width: 6),
              Text(
                'Código de uso único · renova em ${segundos}s',
                style: TextStyle(color: Colors.grey.shade700, fontSize: 13),
              ),
            ],
          ),
          const SizedBox(height: 6),
          ClipRRect(
            borderRadius: BorderRadius.circular(4),
            child: LinearProgressIndicator(
              value: segundos / CodigoCatraca.duracaoJanelaSegundos,
              minHeight: 5,
              backgroundColor: Colors.grey.shade200,
              color: amigoAtivo ? CoresSmartemia.laranja : CoresSmartemia.azul,
            ),
          ),

          if (_temAmigoTreino) ...[
            const SizedBox(height: 10),
            Row(
              children: [
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      const Text(
                        'Levar um convidado',
                        style: TextStyle(
                          fontSize: 14,
                          fontWeight: FontWeight.w600,
                        ),
                      ),
                      Text(
                        _comAmigo
                            ? 'Convidado incluído: a catraca libera 2 giros.'
                            : 'Amigo do Treino disponível no seu plano.',
                        style: TextStyle(
                          fontSize: 12,
                          color: Colors.grey.shade600,
                        ),
                      ),
                    ],
                  ),
                ),
                Switch(
                  value: _comAmigo,
                  activeTrackColor: CoresSmartemia.laranja,
                  onChanged: (v) => setState(() => _comAmigo = v),
                ),
              ],
            ),
          ],

          const SizedBox(height: 4),
          Text(
            widget.perfil['nome'] as String,
            style: const TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
          ),
          Text(
            plano != null ? 'Plano $plano' : 'Nenhum plano ativo',
            style: TextStyle(color: Colors.grey.shade600),
          ),
          const SizedBox(height: 8),
          Text(
            Academia.poweredBy,
            style: TextStyle(color: Colors.grey.shade400, fontSize: 11),
          ),
          const SizedBox(height: 4),
          TextButton.icon(
            onPressed: () async {
              await Clipboard.setData(ClipboardData(text: _conteudoQr));
              if (mounted) {
                ScaffoldMessenger.of(context).showSnackBar(
                  const SnackBar(
                    content: Text('Código atual copiado (vale uma única vez).'),
                  ),
                );
              }
            },
            icon: const Icon(Icons.copy, size: 16),
            label: const Text('Copiar código atual'),
          ),
        ],
      ),
    );
  }

  Future<void> _executarAcaoConta(String acao) async {
    switch (acao) {
      case 'sair':
        await widget.aoSair();
        break;
      case 'renovar-qr':
        await _renovarQr();
        break;
      case 'alterar-senha':
        await _alterarSenha();
        break;
    }
  }

  Future<void> _renovarQr() async {
    final confirmado = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(20)),
        title: const Text('Renovar carteirinha?'),
        content: const Text(
          'A chave da sua carteirinha será trocada: códigos gerados em outro '
          'aparelho param de funcionar na hora. Use se perdeu o celular ou '
          'suspeita que alguém copiou sua conta.',
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx, false),
            child: const Text('Cancelar'),
          ),
          FilledButton(
            onPressed: () => Navigator.pop(ctx, true),
            child: const Text('Renovar'),
          ),
        ],
      ),
    );

    if (confirmado != true) return;

    try {
      await ApiClient.instancia.renovarQrCode();
      await widget.aoAtualizar();
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(
            content: Text('Carteirinha renovada. A anterior foi invalidada.'),
          ),
        );
      }
    } on ApiException catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context)
            .showSnackBar(SnackBar(content: Text(e.mensagem)));
      }
    }
  }

  Future<void> _alterarSenha() async {
    final atual = TextEditingController();
    final nova = TextEditingController();

    final confirmado = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(20)),
        title: const Text('Alterar senha'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            TextField(
              controller: atual,
              obscureText: true,
              decoration: const InputDecoration(labelText: 'Senha atual'),
            ),
            const SizedBox(height: 8),
            TextField(
              controller: nova,
              obscureText: true,
              decoration: const InputDecoration(
                labelText: 'Nova senha (mínimo 6 caracteres)',
              ),
            ),
          ],
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx, false),
            child: const Text('Cancelar'),
          ),
          FilledButton(
            onPressed: () => Navigator.pop(ctx, true),
            child: const Text('Salvar'),
          ),
        ],
      ),
    );

    if (confirmado != true) return;

    try {
      await ApiClient.instancia.alterarSenha(atual.text, nova.text);
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Senha alterada com sucesso.')),
        );
      }
    } on ApiException catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context)
            .showSnackBar(SnackBar(content: Text(e.mensagem)));
      }
    }
  }

  Widget _seloStatus(String? status) {
    final (cor, texto, icone) = switch (status) {
      'Ativa' => (CoresSmartemia.sucesso, 'ATIVO', Icons.check_circle),
      'Bloqueada' => (CoresSmartemia.alerta, 'BLOQUEADO', Icons.block),
      'AguardandoPagamento' => (
        CoresSmartemia.atencao,
        'PAGAMENTO PENDENTE',
        Icons.schedule,
      ),
      'Cancelada' => (Colors.grey, 'CANCELADO', Icons.cancel),
      _ => (CoresSmartemia.atencao, 'SEM PLANO', Icons.info),
    };

    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 5),
      decoration: BoxDecoration(
        color: cor.withValues(alpha: .12),
        borderRadius: BorderRadius.circular(20),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          Icon(icone, color: cor, size: 14),
          const SizedBox(width: 4),
          Text(
            texto,
            style: TextStyle(
              color: cor,
              fontSize: 11,
              fontWeight: FontWeight.w800,
            ),
          ),
        ],
      ),
    );
  }

  Widget _avisoBloqueado() {
    return Container(
      margin: const EdgeInsets.only(bottom: 16),
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: CoresSmartemia.alerta,
        borderRadius: BorderRadius.circular(16),
      ),
      child: Column(
        children: [
          const Row(
            children: [
              Icon(Icons.lock, color: Colors.white),
              SizedBox(width: 12),
              Expanded(
                child: Text(
                  'Acesso bloqueado por mensalidade em atraso. '
                  'A catraca não vai liberar a entrada até o pagamento.',
                  style: TextStyle(
                    color: Colors.white,
                    fontWeight: FontWeight.w500,
                  ),
                ),
              ),
            ],
          ),
          const SizedBox(height: 12),
          FilledButton.icon(
            style: FilledButton.styleFrom(
              backgroundColor: Colors.white,
              foregroundColor: CoresSmartemia.alerta,
              minimumSize: const Size.fromHeight(44),
            ),
            onPressed: widget.aoIrParaFinanceiro,
            icon: const Icon(Icons.pix, size: 18),
            label: const Text('Pagar agora e desbloquear'),
          ),
        ],
      ),
    );
  }

  Widget _avisoAguardandoPagamento() {
    return Container(
      margin: const EdgeInsets.only(bottom: 16),
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: Colors.white.withValues(alpha: .1),
        borderRadius: BorderRadius.circular(16),
        border: Border.all(color: CoresSmartemia.laranja),
      ),
      child: Column(
        children: [
          const Row(
            children: [
              Icon(Icons.schedule, color: Colors.white),
              SizedBox(width: 12),
              Expanded(
                child: Text(
                  'Seu plano será ativado após o pagamento da primeira '
                  'mensalidade. Até lá, a catraca não libera a entrada.',
                  style: TextStyle(
                    color: Colors.white,
                    fontWeight: FontWeight.w500,
                  ),
                ),
              ),
            ],
          ),
          const SizedBox(height: 12),
          FilledButton.icon(
            style: FilledButton.styleFrom(
              backgroundColor: CoresSmartemia.laranja,
              minimumSize: const Size.fromHeight(44),
            ),
            onPressed: widget.aoIrParaFinanceiro,
            icon: const Icon(Icons.pix, size: 18),
            label: const Text('Pagar primeira mensalidade'),
          ),
        ],
      ),
    );
  }

  Widget _avisoSemPlano() {
    return Container(
      margin: const EdgeInsets.only(bottom: 16),
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: Colors.white.withValues(alpha: .1),
        borderRadius: BorderRadius.circular(16),
        border: Border.all(color: CoresSmartemia.laranja),
      ),
      child: Column(
        children: [
          const Text(
            'Você ainda não tem um plano. Escolha o seu e comece a treinar!',
            style: TextStyle(color: Colors.white),
            textAlign: TextAlign.center,
          ),
          const SizedBox(height: 12),
          FilledButton(
            style: FilledButton.styleFrom(
              backgroundColor: CoresSmartemia.laranja,
              minimumSize: const Size.fromHeight(44),
            ),
            onPressed: () async {
              await Navigator.of(context)
                  .push(MaterialPageRoute(builder: (_) => const TelaPlanos()));
              await widget.aoAtualizar();
            },
            child: const Text('Ver planos'),
          ),
        ],
      ),
    );
  }
}
