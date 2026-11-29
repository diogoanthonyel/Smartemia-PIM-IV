import 'package:flutter_test/flutter_test.dart';

import 'package:smartemia_vitrine/main.dart';

void main() {
  testWidgets('Vitrine abre com a marca e a proposta da Smartemia',
      (tester) async {
    await tester.pumpWidget(const SmartemiaVitrineApp());
    await tester.pump();

    expect(find.text('Smartemia'), findsOneWidget);
    expect(find.text('Nossa solução'), findsOneWidget);
  });
}
