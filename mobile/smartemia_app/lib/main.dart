import 'package:flutter/material.dart';

import 'api/api_client.dart';
import 'telas/tela_home.dart';
import 'telas/tela_inicio.dart';
import 'telas/tela_login.dart';
import 'telas/tela_planos.dart';
import 'tema.dart';

Future<void> main() async {
  WidgetsFlutterBinding.ensureInitialized();
  await ApiClient.instancia.carregarSessao();
  runApp(const SmartemiaApp());
}

class SmartemiaApp extends StatelessWidget {
  const SmartemiaApp({super.key});

  @override
  Widget build(BuildContext context) {
    final params = ApiClient.demo
        ? Uri.base.queryParameters
        : const <String, String>{};
    final aba = int.tryParse(params['aba'] ?? '') ?? 0;

    final Widget inicio = switch (params['tela']) {
      'login' => const TelaLogin(),
      'planos' => const TelaPlanos(),
      'home' => TelaHome(abaInicial: aba),
      _ => const TelaInicio(),
    };

    return MaterialApp(
      title: 'Academia Pulso',
      debugShowCheckedModeBanner: false,
      theme: temaSmartemia(),
      home: inicio,
    );
  }
}
