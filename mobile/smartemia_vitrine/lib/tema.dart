import 'package:flutter/material.dart';

abstract final class CoresSmartemia {
  static const azulMarinho = Color(0xFF16213E);
  static const azul = Color(0xFF1B2A4A);
  static const indigo = Color(0xFF3B4B8C);
  static const teal = Color(0xFF00BFA6);
  static const fundo = Color(0xFFF4F6FA);
  static const alerta = Color(0xFFE5484D);
  static const sucesso = Color(0xFF16A34A);

  static const gradienteMarca = LinearGradient(
    begin: Alignment.topLeft,
    end: Alignment.bottomRight,
    colors: [azulMarinho, azul, indigo],
  );
}

ThemeData temaSmartemia() {
  final esquema = ColorScheme.fromSeed(seedColor: CoresSmartemia.azul).copyWith(
    primary: CoresSmartemia.azul,
    secondary: CoresSmartemia.teal,
    surface: Colors.white,
  );

  return ThemeData(
    useMaterial3: true,
    colorScheme: esquema,
    scaffoldBackgroundColor: CoresSmartemia.fundo,
    cardTheme: CardThemeData(
      elevation: 0,
      color: Colors.white,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(16),
        side: BorderSide(color: Colors.black.withValues(alpha: .06)),
      ),
      margin: EdgeInsets.zero,
    ),
    filledButtonTheme: FilledButtonThemeData(
      style: FilledButton.styleFrom(
        minimumSize: const Size.fromHeight(50),
        backgroundColor: CoresSmartemia.teal,
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
        textStyle: const TextStyle(fontSize: 16, fontWeight: FontWeight.w600),
      ),
    ),
  );
}
