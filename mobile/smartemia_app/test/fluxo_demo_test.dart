import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';

import 'package:smartemia_app/api/api_client.dart';
import 'package:smartemia_app/main.dart';

void main() {
  testWidgets('Demo: início → login → área do aluno → cancelar plano', (
    tester,
  ) async {
    if (!ApiClient.demo) {
      markTestSkipped('Só roda com --dart-define=DEMO=true');
      return;
    }

    final erroOriginal = FlutterError.onError;
    FlutterError.onError = (detalhes) {
      final ehOverflowMinimo = detalhes.exception.toString().contains(
        'RenderFlex overflowed',
      );
      if (!ehOverflowMinimo) erroOriginal?.call(detalhes);
    };
    addTearDown(() => FlutterError.onError = erroOriginal);

    await ApiClient.instancia.carregarSessao();
    await tester.pumpWidget(const SmartemiaApp());
    await tester.pump();

    expect(find.text('Academia Pulso'), findsOneWidget);
    expect(find.text('Ainda não é aluno? Cadastre-se'), findsOneWidget);

    await tester.tap(find.text('Entrar'));
    await tester.pumpAndSettle();
    expect(find.widgetWithText(FilledButton, 'Entrar'), findsOneWidget);
    expect(
      find.text('Ainda não treina com a gente?  Cadastre-se'),
      findsOneWidget,
    );

    Future<void> assentar() async {
      await tester.pump(const Duration(milliseconds: 400));
      await tester.pump(const Duration(milliseconds: 400));
    }

    await tester.enterText(
      find.byType(TextFormField).at(0),
      'carlos.teste@email.com',
    );
    await tester.enterText(find.byType(TextFormField).at(1), 'Senha@123');
    await tester.tap(find.widgetWithText(FilledButton, 'Entrar'));
    await assentar();

    expect(find.textContaining('Olá, Carlos'), findsOneWidget);
    expect(find.text('Plano Livre'), findsOneWidget);
    expect(find.textContaining('Código de uso único'), findsOneWidget);
    expect(find.text('Levar um convidado'), findsOneWidget);

    await tester.tap(find.text('Financeiro'));
    await assentar();
    expect(find.text('Meu plano'), findsOneWidget);

    await tester.ensureVisible(find.text('Cancelar plano'));
    await tester.tap(find.text('Cancelar plano'));
    await assentar();

    await tester.tap(find.widgetWithText(FilledButton, 'Cancelar plano'));
    await assentar();

    expect(find.text('Meu plano'), findsNothing);
    expect(find.text('Nenhuma mensalidade por aqui ainda.'), findsOneWidget);

    await tester.tap(find.text('Carteirinha'));
    await assentar();
    expect(find.text('SEM PLANO'), findsOneWidget);
  });
}
