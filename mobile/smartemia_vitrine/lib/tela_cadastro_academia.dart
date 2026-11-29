import 'dart:convert';
import 'dart:io' show Platform;

import 'package:flutter/foundation.dart' show kIsWeb;
import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;

import 'tema.dart';

class TelaCadastroAcademia extends StatefulWidget {
  const TelaCadastroAcademia({super.key});

  @override
  State<TelaCadastroAcademia> createState() => _TelaCadastroAcademiaState();
}

class _TelaCadastroAcademiaState extends State<TelaCadastroAcademia> {
  static String get _baseUrl {
    const definido = String.fromEnvironment('API_URL');
    if (definido.isNotEmpty) return definido;
    if (kIsWeb) return 'http://localhost:5080';
    if (Platform.isAndroid) return 'http://10.0.2.2:5080';
    return 'http://localhost:5080';
  }

  final _form = GlobalKey<FormState>();
  final _nomeAcademia = TextEditingController();
  final _cnpj = TextEditingController();
  final _cep = TextEditingController();
  final _logradouro = TextEditingController();
  final _bairro = TextEditingController();
  final _cidade = TextEditingController();
  final _uf = TextEditingController();
  final _telefone = TextEditingController();
  final _nomeGestor = TextEditingController();
  final _email = TextEditingController();
  final _senha = TextEditingController();

  bool _enviando = false;
  bool _enviado = false;
  bool _buscandoCep = false;
  String? _erro;
  String? _avisoCep;

  Future<void> _buscarCep() async {
    final cep = _cep.text.replaceAll(RegExp(r'\D'), '');
    if (cep.length != 8) {
      setState(() => _avisoCep = 'Informe um CEP com 8 dígitos.');
      return;
    }

    setState(() {
      _buscandoCep = true;
      _avisoCep = null;
    });

    try {
      final resposta =
          await http.get(Uri.parse('https://viacep.com.br/ws/$cep/json/'));
      final corpo = jsonDecode(utf8.decode(resposta.bodyBytes));

      if (resposta.statusCode != 200 || corpo is! Map || corpo['erro'] == true) {
        setState(() => _avisoCep = 'CEP não encontrado. Preencha o endereço manualmente.');
        return;
      }

      setState(() {
        _logradouro.text = (corpo['logradouro'] as String?) ?? '';
        _bairro.text = (corpo['bairro'] as String?) ?? '';
        _cidade.text = (corpo['localidade'] as String?) ?? '';
        _uf.text = (corpo['uf'] as String?) ?? '';
        _avisoCep = 'Endereço preenchido pelo CEP. Confira e complete o número.';
      });
    } catch (_) {
      setState(() =>
          _avisoCep = 'Não foi possível consultar o CEP. Preencha manualmente.');
    } finally {
      if (mounted) setState(() => _buscandoCep = false);
    }
  }

  Future<void> _enviar() async {
    if (!_form.currentState!.validate()) return;
    setState(() {
      _enviando = true;
      _erro = null;
    });

    try {
      final resposta = await http.post(
        Uri.parse('$_baseUrl/api/academias'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'nomeAcademia': _nomeAcademia.text.trim(),
          'cnpj': _cnpj.text.trim(),
          'cep': _cep.text.trim().isEmpty ? null : _cep.text.trim(),
          'logradouro':
              _logradouro.text.trim().isEmpty ? null : _logradouro.text.trim(),
          'bairro': _bairro.text.trim().isEmpty ? null : _bairro.text.trim(),
          'cidade': _cidade.text.trim(),
          'uf': _uf.text.trim(),
          'telefone': _telefone.text.trim().isEmpty ? null : _telefone.text.trim(),
          'nomeGestor': _nomeGestor.text.trim(),
          'email': _email.text.trim(),
          'senha': _senha.text,
        }),
      );

      if (resposta.statusCode >= 200 && resposta.statusCode < 300) {
        setState(() => _enviado = true);
      } else {
        final corpo = jsonDecode(utf8.decode(resposta.bodyBytes));
        setState(() => _erro = corpo is Map && corpo['erro'] is String
            ? corpo['erro'] as String
            : 'Não foi possível enviar o cadastro (HTTP ${resposta.statusCode}).');
      }
    } catch (_) {
      setState(() =>
          _erro = 'Sem comunicação com a plataforma. Tente novamente mais tarde.');
    } finally {
      if (mounted) setState(() => _enviando = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: CoresSmartemia.fundo,
      appBar: AppBar(
        title: const Text('Cadastre sua academia'),
        foregroundColor: Colors.white,
        flexibleSpace: Container(
          decoration: const BoxDecoration(gradient: CoresSmartemia.gradienteMarca),
        ),
      ),
      body: Center(
        child: ConstrainedBox(
          constraints: const BoxConstraints(maxWidth: 480),
          child: _enviado ? _confirmacao() : _formulario(),
        ),
      ),
    );
  }

  Widget _confirmacao() {
    return Padding(
      padding: const EdgeInsets.all(24),
      child: Column(
        mainAxisAlignment: MainAxisAlignment.center,
        children: [
          const Icon(Icons.mark_email_read_outlined,
              size: 64, color: CoresSmartemia.teal),
          const SizedBox(height: 16),
          const Text('Cadastro recebido!',
              style: TextStyle(fontSize: 22, fontWeight: FontWeight.bold)),
          const SizedBox(height: 8),
          Text(
            'Nossa equipe vai analisar os dados da academia. Assim que o cadastro '
            'for aprovado, você poderá entrar no painel do estabelecimento com o '
            'e-mail e a senha informados.',
            textAlign: TextAlign.center,
            style: TextStyle(color: Colors.grey.shade700, height: 1.5),
          ),
          const SizedBox(height: 24),
          FilledButton(
            onPressed: () => Navigator.of(context).pop(),
            child: const Text('Voltar'),
          ),
        ],
      ),
    );
  }

  Widget _formulario() {
    return SingleChildScrollView(
      padding: const EdgeInsets.all(20),
      child: Form(
        key: _form,
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Text(
              'Preencha os dados abaixo. O cadastro passa pela aprovação da '
              'equipe Smartemia antes de a academia entrar em operação.',
              style: TextStyle(color: Colors.grey.shade700),
            ),
            const SizedBox(height: 16),
            if (_erro != null) ...[
              Container(
                padding: const EdgeInsets.all(12),
                decoration: BoxDecoration(
                  color: CoresSmartemia.alerta.withValues(alpha: .1),
                  borderRadius: BorderRadius.circular(10),
                ),
                child: Text(_erro!,
                    style: const TextStyle(color: CoresSmartemia.alerta)),
              ),
              const SizedBox(height: 12),
            ],
            const Text('Dados da academia',
                style: TextStyle(fontWeight: FontWeight.w700)),
            const SizedBox(height: 8),
            TextFormField(
              controller: _nomeAcademia,
              decoration: const InputDecoration(
                  labelText: 'Nome da academia', border: OutlineInputBorder()),
              validator: (v) =>
                  v == null || v.trim().length < 3 ? 'Informe o nome' : null,
            ),
            const SizedBox(height: 12),
            TextFormField(
              controller: _cnpj,
              keyboardType: TextInputType.number,
              decoration: const InputDecoration(
                  labelText: 'CNPJ (somente números)', border: OutlineInputBorder()),
              validator: (v) {
                final digitos = (v ?? '').replaceAll(RegExp(r'\D'), '');
                return digitos.length != 14 ? 'CNPJ deve ter 14 dígitos' : null;
              },
            ),
            const SizedBox(height: 12),
            Row(
              children: [
                Expanded(
                  child: TextFormField(
                    controller: _cep,
                    keyboardType: TextInputType.number,
                    decoration: const InputDecoration(
                        labelText: 'CEP', border: OutlineInputBorder()),
                    onFieldSubmitted: (_) => _buscarCep(),
                    validator: (v) {
                      final digitos = (v ?? '').replaceAll(RegExp(r'\D'), '');
                      return digitos.length != 8 ? 'CEP deve ter 8 dígitos' : null;
                    },
                  ),
                ),
                const SizedBox(width: 8),
                SizedBox(
                  height: 56,
                  child: OutlinedButton.icon(
                    onPressed: _buscandoCep ? null : _buscarCep,
                    icon: _buscandoCep
                        ? const SizedBox(
                            height: 16, width: 16,
                            child: CircularProgressIndicator(strokeWidth: 2))
                        : const Icon(Icons.search),
                    label: const Text('Buscar CEP'),
                  ),
                ),
              ],
            ),
            if (_avisoCep != null) ...[
              const SizedBox(height: 6),
              Text(_avisoCep!,
                  style: const TextStyle(
                      color: CoresSmartemia.azul, fontSize: 13)),
            ],
            const SizedBox(height: 12),
            TextFormField(
              controller: _logradouro,
              decoration: const InputDecoration(
                  labelText: 'Endereço (rua, número)',
                  border: OutlineInputBorder()),
            ),
            const SizedBox(height: 12),
            Row(
              children: [
                Expanded(
                  flex: 2,
                  child: TextFormField(
                    controller: _bairro,
                    decoration: const InputDecoration(
                        labelText: 'Bairro', border: OutlineInputBorder()),
                  ),
                ),
                const SizedBox(width: 8),
                Expanded(
                  flex: 2,
                  child: TextFormField(
                    controller: _cidade,
                    decoration: const InputDecoration(
                        labelText: 'Cidade', border: OutlineInputBorder()),
                    validator: (v) =>
                        v == null || v.trim().isEmpty ? 'Informe a cidade' : null,
                  ),
                ),
                const SizedBox(width: 8),
                Expanded(
                  child: TextFormField(
                    controller: _uf,
                    maxLength: 2,
                    textCapitalization: TextCapitalization.characters,
                    decoration: const InputDecoration(
                        labelText: 'UF',
                        counterText: '',
                        border: OutlineInputBorder()),
                    validator: (v) =>
                        v == null || v.trim().length != 2 ? 'UF' : null,
                  ),
                ),
              ],
            ),
            const SizedBox(height: 12),
            TextFormField(
              controller: _telefone,
              keyboardType: TextInputType.phone,
              decoration: const InputDecoration(
                  labelText: 'Telefone (opcional)', border: OutlineInputBorder()),
            ),
            const SizedBox(height: 20),
            const Text('Conta do gestor',
                style: TextStyle(fontWeight: FontWeight.w700)),
            const SizedBox(height: 8),
            TextFormField(
              controller: _nomeGestor,
              decoration: const InputDecoration(
                  labelText: 'Nome do responsável', border: OutlineInputBorder()),
              validator: (v) =>
                  v == null || v.trim().length < 5 ? 'Informe o nome completo' : null,
            ),
            const SizedBox(height: 12),
            TextFormField(
              controller: _email,
              keyboardType: TextInputType.emailAddress,
              decoration: const InputDecoration(
                  labelText: 'E-mail de acesso', border: OutlineInputBorder()),
              validator: (v) =>
                  v == null || !v.contains('@') ? 'Informe um e-mail válido' : null,
            ),
            const SizedBox(height: 12),
            TextFormField(
              controller: _senha,
              obscureText: true,
              decoration: const InputDecoration(
                  labelText: 'Senha (mínimo 6 caracteres)',
                  border: OutlineInputBorder()),
              validator: (v) =>
                  v == null || v.length < 6 ? 'A senha deve ter 6+ caracteres' : null,
            ),
            const SizedBox(height: 20),
            FilledButton(
              onPressed: _enviando ? null : _enviar,
              child: _enviando
                  ? const SizedBox(
                      height: 20, width: 20,
                      child: CircularProgressIndicator(strokeWidth: 2))
                  : const Text('Enviar cadastro para aprovação'),
            ),
          ],
        ),
      ),
    );
  }
}
