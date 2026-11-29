import 'package:flutter/material.dart';

import 'tela_vitrine.dart';
import 'tema.dart';

void main() => runApp(const SmartemiaVitrineApp());

class SmartemiaVitrineApp extends StatelessWidget {
  const SmartemiaVitrineApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'Smartemia',
      debugShowCheckedModeBanner: false,
      theme: temaSmartemia(),
      home: const TelaVitrine(),
    );
  }
}
