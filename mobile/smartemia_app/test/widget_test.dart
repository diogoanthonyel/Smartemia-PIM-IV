import 'package:flutter_test/flutter_test.dart';

import 'package:smartemia_app/main.dart';

void main() {
  testWidgets('App abre na tela institucional da academia', (tester) async {
    await tester.pumpWidget(const SmartemiaApp());
    await tester.pump();

    expect(find.text('Academia Pulso'), findsOneWidget);
    expect(find.text('Área do aluno'), findsOneWidget);
  });
}
