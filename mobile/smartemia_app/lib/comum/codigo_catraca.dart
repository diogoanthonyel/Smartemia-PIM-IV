import 'dart:convert';

import 'package:crypto/crypto.dart';

class CodigoCatraca {
  static const int duracaoJanelaSegundos = 30;
  static const String prefixo = 'SMT1';

  static int _unixAgora() =>
      DateTime.now().toUtc().millisecondsSinceEpoch ~/ 1000;

  static int janelaAtual() => _unixAgora() ~/ duracaoJanelaSegundos;

  static int segundosRestantes() =>
      duracaoJanelaSegundos - (_unixAgora() % duracaoJanelaSegundos);

  static String calcular(String segredo, int janela, bool comAmigo) {
    final chave = utf8.encode(segredo.toLowerCase());
    final mensagem = utf8.encode('$janela:${comAmigo ? 1 : 0}');
    final hash = Hmac(sha256, chave).convert(mensagem).bytes;

    final offset = hash[hash.length - 1] & 0x0f;
    final valor =
        ((hash[offset] & 0x7f) << 24) |
        (hash[offset + 1] << 16) |
        (hash[offset + 2] << 8) |
        hash[offset + 3];

    return (valor % 100000000).toString().padLeft(8, '0');
  }

  static String gerarConteudo(int alunoId, String segredo, bool comAmigo) =>
      '$prefixo:$alunoId:${comAmigo ? 1 : 0}:'
      '${calcular(segredo, janelaAtual(), comAmigo)}';
}
