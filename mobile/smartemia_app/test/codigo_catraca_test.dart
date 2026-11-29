import 'package:flutter_test/flutter_test.dart';

import 'package:smartemia_app/comum/codigo_catraca.dart';

void main() {
  const segredo = 'fd2b7094-1db5-41ce-8513-917a10342bfe';

  test('Vetores de referência cruzada com o servidor (.NET)', () {
    expect(CodigoCatraca.calcular(segredo, 59000000, false), '15574275');
    expect(CodigoCatraca.calcular(segredo, 59000000, true), '48311537');
    expect(CodigoCatraca.calcular(segredo, 59000001, false), '76934904');
  });

  test('Flag do Amigo do Treino muda o código', () {
    final sem = CodigoCatraca.calcular(segredo, 60000000, false);
    final com = CodigoCatraca.calcular(segredo, 60000000, true);
    expect(sem, isNot(com));
  });

  test('Conteúdo do QR tem o formato esperado', () {
    final conteudo = CodigoCatraca.gerarConteudo(42, segredo, true);
    final partes = conteudo.split(':');
    expect(partes.length, 4);
    expect(partes[0], 'SMT1');
    expect(partes[1], '42');
    expect(partes[2], '1');
    expect(partes[3].length, 8);
  });
}
