import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:qr_flutter/qr_flutter.dart';

import '../api/api_client.dart';
import '../tema.dart';

class TelaPagamento extends StatefulWidget {
  const TelaPagamento({
    super.key,
    required this.mensalidadeId,
    required this.valor,
  });

  final int mensalidadeId;
  final double valor;

  @override
  State<TelaPagamento> createState() => _TelaPagamentoState();
}

class _TelaPagamentoState extends State<TelaPagamento> {
  String _forma = 'pix';
  bool _ocupado = false;

  Map<String, dynamic>? _pix;
  String? _erroPix;

  final _numeroCartao = TextEditingController();
  final _nomeCartao = TextEditingController();
  final _validadeCartao = TextEditingController();
  final _cvvCartao = TextEditingController();
  final _formCartao = GlobalKey<FormState>();

  @override
  void initState() {
    super.initState();
    _carregarPix();
  }

  @override
  void dispose() {
    _numeroCartao.dispose();
    _nomeCartao.dispose();
    _validadeCartao.dispose();
    _cvvCartao.dispose();
    super.dispose();
  }

  Future<void> _carregarPix() async {
    try {
      final pix = await ApiClient.instancia.gerarPix(widget.mensalidadeId);
      if (mounted) setState(() => _pix = pix);
    } on ApiException catch (e) {
      if (mounted) setState(() => _erroPix = e.mensagem);
    } catch (_) {
      if (mounted) {
        setState(() => _erroPix = 'Não foi possível gerar a cobrança Pix.');
      }
    }
  }

  String get _valorFormatado =>
      'R\$ ${widget.valor.toStringAsFixed(2).replaceAll('.', ',')}';

  Future<void> _confirmar(String formaPagamento) async {
    setState(() => _ocupado = true);
    try {
      await ApiClient.instancia.pagarMensalidade(
        widget.mensalidadeId,
        formaPagamento: formaPagamento,
      );
      if (!mounted) return;
      Navigator.of(context).pop(true);
    } on ApiException catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(
        context,
      ).showSnackBar(SnackBar(content: Text(e.mensagem)));
    } finally {
      if (mounted) setState(() => _ocupado = false);
    }
  }

  Future<void> _pagarComCartao() async {
    if (!(_formCartao.currentState?.validate() ?? false)) return;

    final digitos = _numeroCartao.text.replaceAll(RegExp(r'\D'), '');
    final finalCartao = digitos.substring(digitos.length - 4);
    await _confirmar('Cartão de crédito (final $finalCartao)');
  }

  static bool _luhnValido(String numero) {
    final digitos = numero.replaceAll(RegExp(r'\D'), '');
    if (digitos.length < 13 || digitos.length > 19) return false;

    var soma = 0;
    var dobrar = false;
    for (var i = digitos.length - 1; i >= 0; i--) {
      var d = int.parse(digitos[i]);
      if (dobrar) {
        d *= 2;
        if (d > 9) d -= 9;
      }
      soma += d;
      dobrar = !dobrar;
    }
    return soma % 10 == 0;
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: CoresSmartemia.fundo,
      appBar: AppBar(
        title: const Text('Pagamento'),
        flexibleSpace: Container(
          decoration: const BoxDecoration(
            gradient: CoresSmartemia.gradienteMarca,
          ),
        ),
      ),
      body: Center(
        child: ConstrainedBox(
          constraints: const BoxConstraints(maxWidth: 430),
          child: ListView(
            padding: const EdgeInsets.all(20),
            children: [
              Card(
                child: Padding(
                  padding: const EdgeInsets.all(16),
                  child: Row(
                    children: [
                      const Icon(
                        Icons.receipt_long,
                        color: CoresSmartemia.azul,
                      ),
                      const SizedBox(width: 12),
                      const Expanded(child: Text('Valor da mensalidade')),
                      Text(
                        _valorFormatado,
                        style: const TextStyle(
                          fontSize: 20,
                          fontWeight: FontWeight.bold,
                          color: CoresSmartemia.azul,
                        ),
                      ),
                    ],
                  ),
                ),
              ),
              const SizedBox(height: 14),
              SegmentedButton<String>(
                segments: const [
                  ButtonSegment(
                    value: 'pix',
                    label: Text('Pix'),
                    icon: Icon(Icons.qr_code_2),
                  ),
                  ButtonSegment(
                    value: 'cartao',
                    label: Text('Cartão de crédito'),
                    icon: Icon(Icons.credit_card),
                  ),
                ],
                selected: {_forma},
                onSelectionChanged: (s) => setState(() => _forma = s.first),
              ),
              const SizedBox(height: 16),
              if (_forma == 'pix') _paginaPix() else _paginaCartao(),
              const SizedBox(height: 10),
              Text(
                'Pagamento simulado para demonstração acadêmica: '
                'nenhuma cobrança real é feita.',
                textAlign: TextAlign.center,
                style: TextStyle(color: Colors.grey.shade600, fontSize: 12),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _paginaPix() {
    if (_erroPix != null) {
      return Card(
        child: Padding(
          padding: const EdgeInsets.all(20),
          child: Column(
            children: [
              Text(_erroPix!, textAlign: TextAlign.center),
              const SizedBox(height: 10),
              FilledButton(
                onPressed: () {
                  setState(() => _erroPix = null);
                  _carregarPix();
                },
                child: const Text('Tentar novamente'),
              ),
            ],
          ),
        ),
      );
    }

    if (_pix == null) {
      return const Padding(
        padding: EdgeInsets.all(40),
        child: Center(child: CircularProgressIndicator()),
      );
    }

    final codigo = _pix!['codigoCopiaECola'] as String;

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          children: [
            Text(
              'Escaneie o QR Code no app do seu banco '
              'ou use o copia e cola.',
              textAlign: TextAlign.center,
              style: TextStyle(color: Colors.grey.shade700, fontSize: 13),
            ),
            const SizedBox(height: 12),
            QrImageView(
              data: codigo,
              size: 200,
              backgroundColor: Colors.white,
            ),
            const SizedBox(height: 8),
            Text(
              'Recebedor: ${_pix!['beneficiario']} — chave ${_pix!['chave']}',
              textAlign: TextAlign.center,
              style: TextStyle(color: Colors.grey.shade600, fontSize: 12),
            ),
            const SizedBox(height: 10),
            Container(
              padding: const EdgeInsets.all(10),
              decoration: BoxDecoration(
                color: CoresSmartemia.azul.withValues(alpha: .05),
                borderRadius: BorderRadius.circular(10),
              ),
              child: Text(
                codigo,
                maxLines: 2,
                overflow: TextOverflow.ellipsis,
                style: const TextStyle(fontSize: 11, fontFamily: 'monospace'),
              ),
            ),
            const SizedBox(height: 8),
            TextButton.icon(
              onPressed: () async {
                await Clipboard.setData(ClipboardData(text: codigo));
                if (mounted) {
                  ScaffoldMessenger.of(context).showSnackBar(
                    const SnackBar(content: Text('Código Pix copiado.')),
                  );
                }
              },
              icon: const Icon(Icons.copy, size: 16),
              label: const Text('Copiar código Pix'),
            ),
            const SizedBox(height: 6),
            FilledButton(
              onPressed: _ocupado ? null : () => _confirmar('Pix (app)'),
              style: FilledButton.styleFrom(
                backgroundColor: CoresSmartemia.laranja,
                minimumSize: const Size.fromHeight(48),
              ),
              child: Text('Já paguei — confirmar $_valorFormatado'),
            ),
          ],
        ),
      ),
    );
  }

  Widget _paginaCartao() {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Form(
          key: _formCartao,
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              TextFormField(
                controller: _numeroCartao,
                keyboardType: TextInputType.number,
                inputFormatters: [
                  FilteringTextInputFormatter.digitsOnly,
                  LengthLimitingTextInputFormatter(19),
                ],
                decoration: const InputDecoration(
                  labelText: 'Número do cartão',
                  hintText: '5555 5555 5555 4444',
                  prefixIcon: Icon(Icons.credit_card),
                ),
                validator: (v) => _luhnValido(v ?? '')
                    ? null
                    : 'Número de cartão inválido.',
              ),
              const SizedBox(height: 10),
              TextFormField(
                controller: _nomeCartao,
                textCapitalization: TextCapitalization.characters,
                decoration: const InputDecoration(
                  labelText: 'Nome impresso no cartão',
                ),
                validator: (v) => (v ?? '').trim().length >= 3
                    ? null
                    : 'Informe o nome como está no cartão.',
              ),
              const SizedBox(height: 10),
              Row(
                children: [
                  Expanded(
                    child: TextFormField(
                      controller: _validadeCartao,
                      keyboardType: TextInputType.number,
                      inputFormatters: [
                        FilteringTextInputFormatter.allow(RegExp(r'[\d/]')),
                        LengthLimitingTextInputFormatter(5),
                      ],
                      decoration: const InputDecoration(
                        labelText: 'Validade',
                        hintText: 'MM/AA',
                      ),
                      validator: _validarValidade,
                    ),
                  ),
                  const SizedBox(width: 10),
                  Expanded(
                    child: TextFormField(
                      controller: _cvvCartao,
                      keyboardType: TextInputType.number,
                      obscureText: true,
                      inputFormatters: [
                        FilteringTextInputFormatter.digitsOnly,
                        LengthLimitingTextInputFormatter(4),
                      ],
                      decoration: const InputDecoration(labelText: 'CVV'),
                      validator: (v) => (v ?? '').length >= 3
                          ? null
                          : 'CVV inválido.',
                    ),
                  ),
                ],
              ),
              const SizedBox(height: 16),
              FilledButton(
                onPressed: _ocupado ? null : _pagarComCartao,
                style: FilledButton.styleFrom(
                  backgroundColor: CoresSmartemia.laranja,
                  minimumSize: const Size.fromHeight(48),
                ),
                child: Text('Pagar $_valorFormatado'),
              ),
            ],
          ),
        ),
      ),
    );
  }

  static String? _validarValidade(String? v) {
    final texto = (v ?? '').trim();
    final partes = texto.split('/');
    if (partes.length != 2) return 'Use o formato MM/AA.';

    final mes = int.tryParse(partes[0]);
    final ano = int.tryParse(partes[1]);
    if (mes == null || ano == null || mes < 1 || mes > 12) {
      return 'Validade inválida.';
    }

    final agora = DateTime.now();
    final limite = DateTime(2000 + ano, mes + 1, 1);
    if (!limite.isAfter(agora)) return 'Cartão vencido.';

    return null;
  }
}
