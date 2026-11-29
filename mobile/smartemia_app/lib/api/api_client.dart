import 'dart:convert';
import 'dart:io' show Platform;

import 'package:flutter/foundation.dart' show kIsWeb;
import 'package:http/http.dart' as http;
import 'package:shared_preferences/shared_preferences.dart';

import '../academia.dart';

class ApiException implements Exception {
  ApiException(this.mensagem);
  final String mensagem;

  @override
  String toString() => mensagem;
}

class ApiClient {
  ApiClient._();
  static final ApiClient instancia = ApiClient._();

  static const bool demo = bool.fromEnvironment('DEMO');

  static String get baseUrl {
    const definido = String.fromEnvironment('API_URL');
    if (definido.isNotEmpty) return definido;
    if (kIsWeb) return 'http://localhost:5080';
    if (Platform.isAndroid) return 'http://10.0.2.2:5080';
    return 'http://localhost:5080';
  }

  String? _token;
  String? nomeUsuario;
  bool _demoLogado = false;

  bool get autenticado => demo ? _demoLogado : _token != null;

  Future<void> carregarSessao() async {
    if (demo) return;
    final prefs = await SharedPreferences.getInstance();
    _token = prefs.getString('token');
    nomeUsuario = prefs.getString('nome');
  }

  Future<void> _salvarSessao(String token, String nome) async {
    _token = token;
    nomeUsuario = nome;
    final prefs = await SharedPreferences.getInstance();
    await prefs.setString('token', token);
    await prefs.setString('nome', nome);
  }

  Future<void> sair() async {
    _token = null;
    nomeUsuario = null;
    if (demo) {
      _demoLogado = false;
      return;
    }
    final prefs = await SharedPreferences.getInstance();
    await prefs.remove('token');
    await prefs.remove('nome');
  }

  Map<String, String> get _headers => {
    'Content-Type': 'application/json',
    if (_token != null) 'Authorization': 'Bearer $_token',
  };

  dynamic _tratar(http.Response resposta) {
    final corpo = resposta.body.isEmpty
        ? null
        : jsonDecode(utf8.decode(resposta.bodyBytes));

    if (resposta.statusCode >= 200 && resposta.statusCode < 300) return corpo;

    if (corpo is Map && corpo['erro'] is String) {
      throw ApiException(corpo['erro'] as String);
    }
    if (resposta.statusCode == 401) {
      throw ApiException('Sessão expirada ou credenciais inválidas.');
    }
    throw ApiException(
      'Falha na comunicação com o servidor (HTTP ${resposta.statusCode}).',
    );
  }

  Future<dynamic> get(String caminho) async =>
      _tratar(await http.get(Uri.parse('$baseUrl$caminho'), headers: _headers));

  Future<dynamic> post(String caminho, [Object? corpo]) async => _tratar(
    await http.post(
      Uri.parse('$baseUrl$caminho'),
      headers: _headers,
      body: jsonEncode(corpo ?? {}),
    ),
  );

  Future<void> login(String email, String senha) async {
    if (demo) {
      _demoLogado = true;
      nomeUsuario = _DadosDemo.perfil['nome'] as String;
      return;
    }
    final r = await post('/api/auth/login', {'email': email, 'senha': senha});
    await _salvarSessao(r['token'] as String, r['usuario']['nome'] as String);
  }

  Future<void> registrar({
    required String nome,
    required String cpf,
    required String email,
    required String senha,
    String? telefone,
  }) async {
    if (demo) {
      _DadosDemo.registrar(nome, email);
      _demoLogado = true;
      nomeUsuario = nome;
      return;
    }
    final r = await post('/api/auth/registrar', {
      'academiaId': Academia.academiaId,
      'nome': nome,
      'cpf': cpf,
      'email': email,
      'senha': senha,
      'telefone': telefone,
    });
    await _salvarSessao(r['token'] as String, r['usuario']['nome'] as String);
  }

  Future<Map<String, dynamic>> meuPerfil() async {
    if (demo) return Map<String, dynamic>.from(_DadosDemo.perfil);
    return (await get('/api/alunos/meu-perfil')) as Map<String, dynamic>;
  }

  Future<List<DateTime>> minhaFrequencia() async {
    final List<dynamic> dias = demo
        ? _DadosDemo.frequencia
        : (await get('/api/alunos/minha-frequencia')) as List<dynamic>;

    return dias.map((d) => DateTime.parse(d as String)).toList();
  }

  Future<List<dynamic>> planos() async {
    if (demo) return _DadosDemo.planos;
    return (await get('/api/planos?academiaId=${Academia.academiaId}'))
        as List<dynamic>;
  }

  Future<void> assinar(int planoId) async {
    if (demo) {
      _DadosDemo.assinar(planoId);
      return;
    }
    await post('/api/assinaturas', {'planoId': planoId});
  }

  Future<void> cancelarMinhaAssinatura() async {
    if (demo) {
      _DadosDemo.cancelar();
      return;
    }
    await post('/api/assinaturas/minha/cancelar');
  }

  Future<void> renovarQrCode() async {
    if (demo) {
      _DadosDemo.perfil['qrToken'] =
          'demo-${DateTime.now().millisecondsSinceEpoch}';
      return;
    }
    await post('/api/alunos/renovar-qr');
  }

  Future<void> alterarSenha(String senhaAtual, String novaSenha) async {
    if (demo) return;
    await post('/api/auth/alterar-senha', {
      'senhaAtual': senhaAtual,
      'novaSenha': novaSenha,
    });
  }

  Future<void> pagarMensalidade(
    int mensalidadeId, {
    String formaPagamento = 'Pix (app)',
  }) async {
    if (demo) {
      _DadosDemo.pagar(mensalidadeId);
      return;
    }
    await post('/api/mensalidades/$mensalidadeId/pagar', {
      'formaPagamento': formaPagamento,
    });
  }

  Future<Map<String, dynamic>> gerarPix(int mensalidadeId) async {
    if (demo) return _DadosDemo.gerarPix(mensalidadeId);
    return (await get('/api/mensalidades/$mensalidadeId/pix'))
        as Map<String, dynamic>;
  }
}

class _DadosDemo {
  static final Map<String, dynamic> perfil = {
    'id': 1,
    'nome': 'Carlos Teste da Silva',
    'email': 'carlos.teste@email.com',
    'qrToken': 'fd2b7094-1db5-41ce-8513-917a10342bfe',
    'assinaturaId': 1,
    'planoAtual': 'Livre',
    'precoMensal': 109.90,
    'acessosPorSemana': null,
    'amigoTreino': true,
    'statusAssinatura': 'Ativa',
    'motivoBloqueio': null,
    'mensalidades': <Map<String, dynamic>>[
      {
        'id': 2,
        'competencia': _data(DateTime(_hoje.year, _hoje.month, 1)),
        'vencimento': _data(_hoje.add(const Duration(days: 5))),
        'valor': 109.90,
        'status': 'Aberta',
        'pagaEm': null,
      },
      {
        'id': 1,
        'competencia': _data(DateTime(_hoje.year, _hoje.month - 1, 1)),
        'vencimento': _data(DateTime(_hoje.year, _hoje.month - 1, 5)),
        'valor': 109.90,
        'status': 'Paga',
        'pagaEm': DateTime(
          _hoje.year,
          _hoje.month - 1,
          4,
          9,
          12,
        ).toIso8601String(),
      },
    ],
  };

  static final DateTime _hoje = DateTime.now();

  static String _data(DateTime d) =>
      '${d.year}-${d.month.toString().padLeft(2, '0')}-${d.day.toString().padLeft(2, '0')}';

  static final List<dynamic> frequencia = [
    0,
    1,
    2,
    4,
    6,
    8,
    9,
    11,
    13,
    15,
    16,
    18,
    21,
    23,
    25,
  ].map((atras) => _data(_hoje.subtract(Duration(days: atras)))).toList();

  static final List<dynamic> planos = [
    {
      'id': 1,
      'nome': 'Essencial',
      'descricao': '1 treino por semana. Para começar a criar o hábito.',
      'precoMensal': 59.90,
      'fidelidadeMeses': 1,
      'acessosPorSemana': 1,
    },
    {
      'id': 2,
      'nome': 'Equilíbrio',
      'descricao': '2 treinos por semana. Constância sem pesar no bolso.',
      'precoMensal': 79.90,
      'fidelidadeMeses': 1,
      'acessosPorSemana': 2,
    },
    {
      'id': 3,
      'nome': 'Livre',
      'descricao':
          'Treine todos os dias, quantas vezes quiser, e traga um amigo.',
      'precoMensal': 109.90,
      'fidelidadeMeses': 1,
      'acessosPorSemana': null,
      'permiteAmigoTreino': true,
    },
  ];

  static int _proximoIdMensalidade = 3;

  static void registrar(String nome, String email) {
    perfil['nome'] = nome;
    perfil['email'] = email;
    perfil['assinaturaId'] = null;
    perfil['planoAtual'] = null;
    perfil['precoMensal'] = null;
    perfil['acessosPorSemana'] = null;
    perfil['amigoTreino'] = false;
    perfil['statusAssinatura'] = null;
    perfil['motivoBloqueio'] = null;
    (perfil['mensalidades'] as List).clear();
    frequencia.clear();
  }

  static void assinar(int planoId) {
    if (perfil['statusAssinatura'] != null) {
      throw ApiException(
        'Você já possui uma assinatura vigente. Cancele-a antes de trocar de plano.',
      );
    }

    final plano = planos.firstWhere((p) => p['id'] == planoId);
    final hoje = DateTime.now();
    final data =
        '${hoje.year}-${hoje.month.toString().padLeft(2, '0')}-${hoje.day.toString().padLeft(2, '0')}';

    perfil['assinaturaId'] = 99;
    perfil['planoAtual'] = plano['nome'];
    perfil['precoMensal'] = plano['precoMensal'];
    perfil['acessosPorSemana'] = plano['acessosPorSemana'];
    perfil['amigoTreino'] = plano['permiteAmigoTreino'] == true;
    perfil['statusAssinatura'] = 'AguardandoPagamento';

    (perfil['mensalidades'] as List).insert(0, {
      'id': _proximoIdMensalidade++,
      'competencia': '${hoje.year}-${hoje.month.toString().padLeft(2, '0')}-01',
      'vencimento': data,
      'valor': plano['precoMensal'],
      'status': 'Aberta',
      'pagaEm': null,
    });
  }

  static void cancelar() {
    if (perfil['statusAssinatura'] == null) {
      throw ApiException(
        'Você não possui uma assinatura vigente para cancelar.',
      );
    }
    perfil['assinaturaId'] = null;
    perfil['planoAtual'] = null;
    perfil['precoMensal'] = null;
    perfil['acessosPorSemana'] = null;
    perfil['amigoTreino'] = false;
    perfil['statusAssinatura'] = null;
    perfil['motivoBloqueio'] = null;
    (perfil['mensalidades'] as List).clear();
  }

  static void pagar(int mensalidadeId) {
    final mensalidade = (perfil['mensalidades'] as List)
        .cast<Map<String, dynamic>>()
        .firstWhere((m) => m['id'] == mensalidadeId);

    mensalidade['status'] = 'Paga';
    mensalidade['pagaEm'] = DateTime.now().toIso8601String();

    final restamPendencias = (perfil['mensalidades'] as List)
        .cast<Map<String, dynamic>>()
        .any((m) => m['status'] == 'Aberta' || m['status'] == 'Vencida');

    if (!restamPendencias &&
        (perfil['statusAssinatura'] == 'Bloqueada' ||
            perfil['statusAssinatura'] == 'AguardandoPagamento')) {
      perfil['statusAssinatura'] = 'Ativa';
      perfil['motivoBloqueio'] = null;
    }
  }

  static Map<String, dynamic> gerarPix(int mensalidadeId) {
    final mensalidade = (perfil['mensalidades'] as List)
        .cast<Map<String, dynamic>>()
        .firstWhere((m) => m['id'] == mensalidadeId);

    final valor = (mensalidade['valor'] as num).toDouble();

    return {
      'mensalidadeId': mensalidadeId,
      'valor': valor,
      'vencimento': mensalidade['vencimento'],
      'chave': 'contato@academiapulso.com.br',
      'beneficiario': 'Academia Pulso',
      'codigoCopiaECola': _brCode(
        'contato@academiapulso.com.br',
        'ACADEMIA PULSO',
        'ARACATUBA',
        valor,
        'SMT${mensalidadeId.toString().padLeft(8, '0')}',
      ),
    };
  }

  static String _brCode(
    String chave,
    String nome,
    String cidade,
    double valor,
    String identificador,
  ) {
    String campo(String id, String v) =>
        '$id${v.length.toString().padLeft(2, '0')}$v';

    final payload = [
      campo('00', '01'),
      campo('26', '${campo('00', 'br.gov.bcb.pix')}${campo('01', chave)}'),
      campo('52', '0000'),
      campo('53', '986'),
      campo('54', valor.toStringAsFixed(2)),
      campo('58', 'BR'),
      campo('59', nome),
      campo('60', cidade),
      campo('62', campo('05', identificador)),
      '6304',
    ].join();

    return '$payload${_crc16(payload)}';
  }

  static String _crc16(String payload) {
    var crc = 0xFFFF;

    for (final octeto in payload.codeUnits) {
      crc ^= octeto << 8;
      for (var bit = 0; bit < 8; bit++) {
        crc = (crc & 0x8000) != 0 ? ((crc << 1) ^ 0x1021) : (crc << 1);
        crc &= 0xFFFF;
      }
    }

    return crc.toRadixString(16).toUpperCase().padLeft(4, '0');
  }
}
