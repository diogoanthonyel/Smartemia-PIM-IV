import argparse
import calendar
import os
import random
import subprocess
import sys
import tempfile
import unicodedata
from datetime import date, datetime, time, timedelta

CONTAINER = os.environ.get("SMARTEMIA_SQL_CONTAINER", "smartemia-sql")
SENHA_SA = "Smartemia@2026!"
BANCO = "Smartemia"
SQLCMD = "/opt/mssql-tools18/bin/sqlcmd"

DIAS_DE_HISTORICO = 95
EMAIL_SENHA_MODELO = "mariana.valida@email.com"
INICIO_DA_BASE = datetime(2026, 11, 25, 12, 0)
ALUNA_INADIMPLENTE_DEMO = 2

NOMES_F = [
    "Ana Clara", "Beatriz", "Camila", "Daniela", "Eduarda", "Fernanda", "Gabriela", "Helena",
    "Isabela", "Juliana", "Larissa", "Letícia", "Luana", "Manuela", "Natália", "Patrícia",
    "Rafaela", "Sabrina", "Tatiane", "Vitória", "Yasmin", "Aline", "Bruna", "Carolina",
    "Débora", "Elaine", "Jéssica", "Kelly", "Lívia", "Mirela", "Priscila", "Renata",
    "Simone", "Thaís", "Vanessa", "Akemi", "Jaciara", "Dandara",
]

NOMES_M = [
    "André", "Bruno", "Caio", "Diego", "Eduardo", "Felipe", "Gustavo", "Henrique",
    "Igor", "João Pedro", "Leonardo", "Lucas", "Marcelo", "Mateus", "Nicolas", "Otávio",
    "Paulo", "Rafael", "Rodrigo", "Samuel", "Thiago", "Vinícius", "Wesley", "Alexandre",
    "Douglas", "Fábio", "Guilherme", "Jonas", "Leandro", "Murilo", "Renan", "Sérgio",
    "Tiago", "Kenji", "Ubirajara", "Jamal",
]

SOBRENOMES = [
    "Almeida", "Alves", "Araújo", "Barbosa", "Barros", "Batista", "Borges", "Campos",
    "Cardoso", "Carvalho", "Castro", "Cavalcanti", "Costa", "Dias", "Duarte", "Farias",
    "Fernandes", "Ferreira", "Freitas", "Garcia", "Gomes", "Gonçalves", "Lima", "Lopes",
    "Machado", "Martins", "Medeiros", "Melo", "Mendes", "Miranda", "Monteiro", "Moraes",
    "Moreira", "Moura", "Nascimento", "Nogueira", "Nunes", "Oliveira", "Pereira", "Pinto",
    "Ramos", "Reis", "Ribeiro", "Rocha", "Rodrigues", "Santana", "Santos", "Silva",
    "Soares", "Souza", "Teixeira", "Vieira", "Tanaka", "Yamamoto", "Nakamura", "Sato",
]

FAIXAS = [
    ("manha_cedo", 0.28, 6.0, 8.5),
    ("manha", 0.09, 9.0, 11.0),
    ("almoco", 0.08, 11.5, 13.5),
    ("tarde", 0.13, 15.0, 17.5),
    ("noite", 0.42, 18.0, 21.0),
]

FORMAS = [("Pix (app)", 0.55), ("Cartão de crédito", 0.30), ("Dinheiro (recepção)", 0.15)]

MOTIVO_BLOQUEIO = "Mensalidade vencida ha mais de 5 dias (bloqueio automatico)"
NEGADO_BLOQUEIO = "Acesso bloqueado: mensalidade em atraso. Regularize pelo app."
NEGADO_USADO = "QR Code já utilizado. Aguarde o próximo código no aplicativo."

ACADEMIAS = [
    {
        "id": 1,
        "ddd": "18",
        "catracas": [("CAT-001-01", 0.75), ("CAT-001-02", 0.25)],
        "planos": [("Livre", 0.45), ("Equilíbrio", 0.32), ("Essencial", 0.23)],
        "situacoes": {"Ativa": 36, "Bloqueada": 4, "Cancelada": 7, "Aguardando": 2, "SemPlano": 3},
        "inicio": date(2026, 1, 15),
        "fim_operacao": None,
    },
    {
        "id": 2,
        "ddd": "14",
        "catracas": [("CAT-002-01", 1.0)],
        "planos": [("Livre", 0.55), ("Basico", 0.45)],
        "situacoes": {"Ativa": 13, "Bloqueada": 1, "Cancelada": 2, "Aguardando": 0, "SemPlano": 2},
        "inicio": date(2026, 3, 12),
        "fim_operacao": None,
    },
    {
        "id": 3,
        "ddd": "18",
        "catracas": [("CAT-003-01", 1.0)],
        "planos": [("Mensal", 1.0)],
        "situacoes": {"Ativa": 5, "Bloqueada": 0, "Cancelada": 1, "Aguardando": 0, "SemPlano": 0},
        "inicio": date(2026, 6, 18),
        "fim_operacao": date(2026, 10, 20),
    },
]

PLANOS = {
    (1, "Essencial"): (59.90, 1),
    (1, "Equilíbrio"): (79.90, 2),
    (1, "Livre"): (109.90, None),
    (2, "Basico"): (69.90, 2),
    (2, "Livre"): (99.90, None),
    (3, "Mensal"): (89.90, None),
}


def executar_sql(sql, capturar=False):
    with tempfile.NamedTemporaryFile("w", suffix=".sql", delete=False, encoding="utf-8") as arquivo:
        arquivo.write(sql)
        caminho = arquivo.name

    try:
        subprocess.run(
            ["docker", "cp", caminho, f"{CONTAINER}:/tmp/dados_demo.sql"],
            check=True, capture_output=True,
        )
        comando = [
            "docker", "exec", CONTAINER, SQLCMD, "-C", "-I", "-b", "-f", "65001",
            "-S", "localhost", "-U", "sa", "-P", SENHA_SA, "-d", BANCO,
            "-i", "/tmp/dados_demo.sql",
        ]
        if capturar:
            comando += ["-W", "-h", "-1", "-s", "|"]

        resultado = subprocess.run(comando, capture_output=True, text=True, encoding="utf-8", errors="replace")
        if resultado.returncode != 0:
            print(resultado.stdout[-3000:])
            print(resultado.stderr[-3000:])
            sys.exit("Falha ao executar o SQL; nenhuma alteração foi confirmada.")
        return resultado.stdout
    finally:
        os.unlink(caminho)


def consultar(sql):
    saida = executar_sql("SET NOCOUNT ON;\n" + sql, capturar=True)
    return [linha.split("|") for linha in saida.splitlines() if linha.strip()]


def texto(valor):
    return "NULL" if valor is None else "N'" + str(valor).replace("'", "''") + "'"


def data_sql(valor):
    if valor is None:
        return "NULL"
    if isinstance(valor, datetime):
        return "'" + valor.strftime("%Y-%m-%dT%H:%M:%S") + "'"
    return "'" + valor.strftime("%Y-%m-%d") + "'"


def sem_acentos(valor):
    return "".join(c for c in unicodedata.normalize("NFD", valor) if unicodedata.category(c) != "Mn")


def sortear(opcoes):
    limite = random.random() * sum(peso for _, peso in opcoes)
    acumulado = 0.0
    for valor, peso in opcoes:
        acumulado += peso
        if limite <= acumulado:
            return valor
    return opcoes[-1][0]


def gerar_cpf():
    digitos = [random.randint(0, 9) for _ in range(9)]
    for _ in range(2):
        soma = sum(d * peso for d, peso in zip(digitos, range(len(digitos) + 1, 1, -1)))
        resto = (soma * 10) % 11
        digitos.append(0 if resto == 10 else resto)
    return "".join(map(str, digitos))


def gerar_pessoas(quantidade, emails_usados, cpfs_usados):
    pessoas = []
    while len(pessoas) < quantidade:
        feminino = random.random() < 0.52
        primeiro = random.choice(NOMES_F if feminino else NOMES_M)
        meio, ultimo = random.sample(SOBRENOMES, 2)
        email = sem_acentos(f"{primeiro.split()[0]}.{ultimo}").lower() + "@email.com"
        if email in emails_usados:
            continue

        cpf = gerar_cpf()
        while cpf in cpfs_usados:
            cpf = gerar_cpf()

        emails_usados.add(email)
        cpfs_usados.add(cpf)
        pessoas.append({"nome": f"{primeiro} {meio} {ultimo}", "email": email, "cpf": cpf})
    return pessoas


def dia_no_mes(ano, mes, dia):
    return date(ano, mes, min(dia, calendar.monthrange(ano, mes)[1]))


def meses_entre(inicio, fim):
    ano, mes = inicio.year, inicio.month
    while (ano, mes) <= (fim.year, fim.month):
        yield ano, mes
        mes += 1
        if mes == 13:
            ano, mes = ano + 1, 1


def horario_na_faixa(faixa, dia_semana):
    if dia_semana == 5:
        inicio, fim = 8.0, 12.0
    elif dia_semana == 6:
        inicio, fim = 8.0, 11.0
    else:
        _, _, inicio, fim = next(f for f in FAIXAS if f[0] == faixa)

    hora = random.uniform(inicio, fim) + random.gauss(0, 0.25)
    hora = min(max(hora, 5.75), 21.6)
    minutos = int(hora * 60)
    return time(minutos // 60, minutos % 60, random.randint(0, 59))


def forma_de_pagamento(preferida, final_cartao):
    forma = preferida if random.random() < 0.8 else sortear(FORMAS)
    return f"Cartão de crédito (final {final_cartao})" if forma == "Cartão de crédito" else forma


def planejar_aluno(academia, situacao, hoje):
    inicio_academia = academia["inicio"]
    limite = academia["fim_operacao"] or hoje
    dias_de_casa = (limite - inicio_academia).days

    if situacao == "Aguardando":
        entrada = hoje - timedelta(days=random.randint(0, 2))
    elif situacao == "Cancelada":
        entrada = inicio_academia + timedelta(days=random.randint(0, max(1, dias_de_casa - 120)))
    elif situacao == "Bloqueada":
        entrada = inicio_academia + timedelta(days=random.randint(0, max(1, dias_de_casa - 75)))
    else:
        entrada = inicio_academia + timedelta(days=int(dias_de_casa * random.random() ** 0.8))
        entrada = min(entrada, limite - timedelta(days=4))

    plano = sortear(academia["planos"])
    preco, limite_semanal = PLANOS[(academia["id"], plano)]

    if limite_semanal is None:
        dias_por_semana = sortear([(3, 0.3), (4, 0.3), (5, 0.28), (6, 0.12)])
    else:
        dias_por_semana = limite_semanal

    faixa = sortear([(nome, peso) for nome, peso, _, _ in FAIXAS])

    return {
        "situacao": situacao,
        "entrada": entrada,
        "plano": plano,
        "preco": preco,
        "limite_semanal": limite_semanal,
        "dias_por_semana": dias_por_semana,
        "faixa": faixa,
        "faixa_secundaria": sortear([(nome, peso) for nome, peso, _, _ in FAIXAS]),
        "constancia": random.uniform(0.62, 0.97),
        "forma": sortear(FORMAS),
        "final_cartao": f"{random.randint(0, 9999):04d}",
        "ativo": True,
    }


def montar_financeiro(plano, hoje):
    situacao = plano["situacao"]
    entrada = plano["entrada"]
    mensalidades = []
    assinatura = {"status": 1, "bloqueada_em": None, "motivo": None, "cancelada_em": None}
    fim_dos_acessos = hoje

    if situacao == "SemPlano":
        return None, [], None

    if situacao == "Aguardando":
        assinatura["status"] = 4
        mensalidades.append((date(entrada.year, entrada.month, 1), entrada, 1, None, None))
        return assinatura, mensalidades, None

    ultimo_mes = hoje
    cancelamento = None
    if situacao == "Cancelada":
        cancelamento = entrada + timedelta(days=random.randint(50, 170))
        cancelamento = min(cancelamento, hoje - timedelta(days=random.randint(6, 40)))
        cancelamento = max(cancelamento, entrada + timedelta(days=20))
        ultimo_mes = cancelamento
        assinatura["status"] = 3
        assinatura["cancelada_em"] = datetime.combine(cancelamento, time(random.randint(8, 20), random.randint(0, 59)))
        fim_dos_acessos = cancelamento
        plano["ativo"] = random.random() > 0.7

    competencias = list(meses_entre(entrada, ultimo_mes))
    for indice, (ano, mes) in enumerate(competencias):
        vencimento = entrada if indice == 0 else dia_no_mes(ano, mes, entrada.day)
        if vencimento > ultimo_mes and situacao == "Cancelada":
            mensalidades.append((date(ano, mes, 1), vencimento, 4, None, None))
            continue

        paga_em = datetime.combine(
            vencimento + timedelta(days=0 if indice == 0 else random.randint(-4, 3)),
            time(random.randint(7, 21), random.randint(0, 59), random.randint(0, 59)),
        )
        forma = forma_de_pagamento(plano["forma"], plano["final_cartao"])

        if vencimento > hoje:
            mensalidades.append((date(ano, mes, 1), vencimento, 1, None, None))
        elif paga_em.date() > hoje - timedelta(days=1) and indice > 0:
            status = 1 if vencimento >= hoje else 3
            mensalidades.append((date(ano, mes, 1), vencimento, status, None, None))
        else:
            mensalidades.append((date(ano, mes, 1), vencimento, 2, paga_em, forma))

    if situacao == "Bloqueada":
        pendentes = 1 if random.random() < 0.7 else 2
        ajustadas = []
        candidatas = [m for m in mensalidades if m[1] < hoje - timedelta(days=6)]
        alvo = {m[0] for m in candidatas[-pendentes:]}
        primeira_vencida = None
        for competencia, vencimento, status, paga_em, forma in mensalidades:
            if competencia in alvo or (primeira_vencida and vencimento > primeira_vencida):
                novo_status = 3 if vencimento < hoje else 1
                ajustadas.append((competencia, vencimento, novo_status, None, None))
                primeira_vencida = primeira_vencida or vencimento
            else:
                ajustadas.append((competencia, vencimento, status, paga_em, forma))
        mensalidades = ajustadas

        if primeira_vencida:
            bloqueio = primeira_vencida + timedelta(days=6)
            assinatura["status"] = 2
            assinatura["bloqueada_em"] = datetime.combine(bloqueio, time(6, 0, 12))
            assinatura["motivo"] = MOTIVO_BLOQUEIO
            fim_dos_acessos = bloqueio

    return assinatura, mensalidades, fim_dos_acessos


def gerar_acessos(nome, plano, catracas, inicio, fim, hoje, agora, datas_ocupadas=frozenset(), sempre_sai=False):
    registros = []
    dia = inicio - timedelta(days=inicio.weekday())

    while dia <= fim:
        semana = [dia + timedelta(days=i) for i in range(7)]
        dia += timedelta(days=7)

        if random.random() > plano["constancia"]:
            continue

        candidatos = [d for d in semana if inicio <= d <= fim and d not in datas_ocupadas]
        if not candidatos:
            continue

        quantidade = min(plano["dias_por_semana"], len(candidatos))
        if plano["limite_semanal"] is None and random.random() < 0.3:
            quantidade = max(1, quantidade - 1)

        pesos = [0.2 if d.weekday() == 6 else 0.55 if d.weekday() == 5 else 1.0 for d in candidatos]
        escolhidos = set()
        while len(escolhidos) < quantidade:
            escolhidos.add(random.choices(candidatos, weights=pesos)[0])

        for treino in sorted(escolhidos):
            faixa = plano["faixa"] if random.random() < 0.8 else plano["faixa_secundaria"]
            entrada = datetime.combine(treino, horario_na_faixa(faixa, treino.weekday()))
            if entrada > agora:
                continue

            catraca = sortear(catracas)

            if random.random() < 0.015:
                registros.append((entrada - timedelta(seconds=random.randint(20, 50)), catraca, 1, 2, NEGADO_USADO, True))

            registros.append((entrada, catraca, 1, 1, None, True))

            if plano["limite_semanal"] is None and plano.get("amigo") and random.random() < 0.05:
                registros.append((entrada, catraca, 1, 1, f"Convidado (Amigo do Treino) de {nome}", False))

            saida = entrada + timedelta(minutes=max(35, min(140, random.gauss(76, 18))))
            recente = treino >= hoje - timedelta(days=1)
            if saida <= agora and (sempre_sai or recente or random.random() < 0.96):
                registros.append((saida, sortear(catracas), 2, 1, None, True))

        if plano["limite_semanal"] is not None and random.random() < 0.06:
            extras = [d for d in candidatos if d not in escolhidos]
            if extras:
                tentativa = datetime.combine(random.choice(extras), horario_na_faixa(plano["faixa"], 0))
                if tentativa <= agora:
                    motivo = (
                        f"Limite semanal do plano atingido ({plano['limite_semanal']}x por semana). "
                        "Faça upgrade pelo app para treinar mais vezes."
                    )
                    registros.append((tentativa, sortear(catracas), 1, 2, motivo, True))

    return registros


def sql_acessos(academia_id, registros, variavel_aluno="@a"):
    if not registros:
        return ""

    linhas = []
    for quando, catraca, sentido, resultado, motivo, com_aluno in sorted(registros, key=lambda r: r[0]):
        aluno = variavel_aluno if com_aluno else "NULL"
        linhas.append(
            f"({academia_id}, {aluno}, (SELECT Id FROM Catracas WHERE Codigo = {texto(catraca)}), "
            f"{data_sql(quando)}, {sentido}, {resultado}, {texto(motivo)})"
        )

    blocos = []
    for i in range(0, len(linhas), 400):
        blocos.append(
            "INSERT INTO RegistrosAcesso (AcademiaId, AlunoId, CatracaId, DataHora, Sentido, Resultado, Motivo) VALUES\n"
            + ",\n".join(linhas[i:i + 400]) + ";"
        )
    return "\n".join(blocos)


def sql_plataforma(hoje):
    partes = [
        "UPDATE Academias SET CriadaEm = '2026-01-12T10:15:00', AprovadaEm = '2026-01-13T09:02:00' WHERE Id = 1;",
        "UPDATE Academias SET Status = 2, CriadaEm = '2026-03-09T14:40:00', AprovadaEm = '2026-03-10T08:31:00' WHERE Id = 2;",
        "UPDATE Academias SET Nome = N'Studio Vida Ativa', Cidade = N'Birigui', Uf = N'SP', "
        "EmailContato = N'contato@studiovidaativa.com.br', Telefone = N'(18) 3642-0000', "
        "Logradouro = N'Rua Saudades, 480', Bairro = N'Centro', Cep = N'16200005', "
        "CriadaEm = '2026-06-15T11:20:00', AprovadaEm = '2026-06-16T09:45:00' WHERE Id = 3;",
        "UPDATE Usuarios SET Nome = N'Renata Lima Duarte', Email = N'renata@studiovidaativa.com.br' WHERE Id = 6;",
        "UPDATE Academias SET Nome = N'Arena Fit', Cidade = N'Penápolis', Uf = N'SP', Status = 1, "
        "AprovadaEm = NULL, MotivoRejeicao = NULL, EmailContato = N'contato@arenafit.com.br', "
        "Telefone = N'(18) 3652-0000', Logradouro = N'Avenida Marginal, 1200', Bairro = N'Vila América', "
        "Cep = N'16300005', CriadaEm = '2026-11-23T16:08:00' WHERE Id = 4;",
        "UPDATE Usuarios SET Nome = N'Paulo Henrique Costa', Email = N'paulo@arenafit.com.br' WHERE Id = 7;",
        "IF NOT EXISTS (SELECT 1 FROM Planos WHERE AcademiaId = 2 AND Nome = N'Livre') "
        "INSERT INTO Planos (Nome, Descricao, PrecoMensal, FidelidadeMeses, Ativo, AcessosPorSemana, AcademiaId, PermiteAmigoTreino) "
        "VALUES (N'Livre', N'Treine todos os dias, sem limite de entradas.', 99.90, 1, 1, NULL, 2, 0);",
        "IF NOT EXISTS (SELECT 1 FROM Planos WHERE AcademiaId = 3) "
        "INSERT INTO Planos (Nome, Descricao, PrecoMensal, FidelidadeMeses, Ativo, AcessosPorSemana, AcademiaId, PermiteAmigoTreino) "
        "VALUES (N'Mensal', N'Acesso livre ao estúdio.', 89.90, 1, 1, NULL, 3, 0);",
        "UPDATE Faturas SET Vencimento = '2026-11-10', Status = 2, PagaEm = '2026-11-06T10:12:00', "
        "FormaPagamento = N'Pix (painel)' WHERE AcademiaId = 1 AND Competencia = '2026-11-01';",
        "UPDATE Faturas SET Status = 2, PagaEm = '2026-11-09T15:47:00', FormaPagamento = N'Pix (painel)' "
        "WHERE AcademiaId = 2 AND Competencia = '2026-11-01';",
    ]

    historico = {1: (1, 10, None), 2: (3, 10, None), 3: (6, 10, 10)}
    for academia_id, (mes_inicial, mes_final, mes_vencido) in historico.items():
        for mes in range(mes_inicial, mes_final + 1):
            competencia = date(2026, mes, 1)
            vencimento = date(2026, mes, 10)
            if mes_vencido == mes:
                valores = f"3, NULL, NULL"
            else:
                paga = datetime.combine(vencimento - timedelta(days=random.randint(0, 6)),
                                        time(random.randint(8, 18), random.randint(0, 59)))
                valores = f"2, {data_sql(paga)}, N'Pix (painel)'"
            partes.append(
                f"IF NOT EXISTS (SELECT 1 FROM Faturas WHERE AcademiaId = {academia_id} AND Competencia = {data_sql(competencia)}) "
                f"INSERT INTO Faturas (AcademiaId, Competencia, Vencimento, Valor, Status, PagaEm, FormaPagamento) "
                f"VALUES ({academia_id}, {data_sql(competencia)}, {data_sql(vencimento)}, 299.90, {valores});"
            )

    return "\n".join(partes)


def sql_alunos_existentes(hoje, agora):
    datas_carlos = {
        datetime.strptime(linha[0], "%Y-%m-%d").date()
        for linha in consultar("SELECT DISTINCT CONVERT(varchar(10), DataHora, 23) FROM RegistrosAcesso WHERE AlunoId = 1;")
    }

    partes = [
        "UPDATE Alunos SET Nome = N'Rafael Nogueira Silva' WHERE Id = 3;",
        "UPDATE Usuarios SET Nome = N'Rafael Nogueira Silva' WHERE AlunoId = 3;",
        "UPDATE Alunos SET CriadoEm = '2026-08-05T18:10:00', Telefone = N'(18) 99712-4410' WHERE Id = 1;",
        "DECLARE @carlos int = (SELECT TOP 1 Id FROM Assinaturas WHERE AlunoId = 1 AND Status = 1 ORDER BY InicioEm DESC);",
        "UPDATE Assinaturas SET InicioEm = '2026-08-05T18:20:00' WHERE Id = @carlos;",
        "UPDATE Mensalidades SET Vencimento = '2026-11-05', Status = 2, PagaEm = ISNULL(PagaEm, '2026-11-04T19:02:11'), "
        "FormaPagamento = ISNULL(FormaPagamento, N'Pix (app)') WHERE AssinaturaId = @carlos AND Competencia = '2026-11-01';",
    ]
    for mes, vencimento, paga in [(8, "2026-08-05", "2026-08-05T18:24:40"),
                                  (9, "2026-09-05", "2026-09-04T12:10:05"),
                                  (10, "2026-10-05", "2026-10-05T20:31:52")]:
        partes.append(
            f"IF NOT EXISTS (SELECT 1 FROM Mensalidades WHERE AssinaturaId = @carlos AND Competencia = '2026-{mes:02d}-01') "
            f"INSERT INTO Mensalidades (AssinaturaId, Competencia, Vencimento, Valor, Status, PagaEm, FormaPagamento) "
            f"VALUES (@carlos, '2026-{mes:02d}-01', '{vencimento}', 109.90, 2, '{paga}', N'Pix (app)');"
        )

    carlos = {
        "limite_semanal": None, "dias_por_semana": 5, "faixa": "noite", "faixa_secundaria": "manha_cedo",
        "constancia": 0.95, "amigo": True,
    }
    acessos = gerar_acessos(
        "Carlos Teste da Silva", carlos, ACADEMIAS[0]["catracas"],
        max(date(2026, 8, 6), hoje - timedelta(days=DIAS_DE_HISTORICO)), hoje - timedelta(days=1),
        hoje, agora, datas_ocupadas=datas_carlos, sempre_sai=True,
    )
    partes.append("DECLARE @a int = 1;")
    partes.append(sql_acessos(1, acessos))
    partes.append("GO")

    partes += [
        "UPDATE Alunos SET CriadoEm = '2026-09-23T07:40:00', Telefone = N'(18) 99655-2087' WHERE Id = 2;",
        "IF NOT EXISTS (SELECT 1 FROM Assinaturas WHERE AlunoId = 2 AND Status <> 3)",
        "BEGIN",
        "    INSERT INTO Assinaturas (AlunoId, PlanoId, InicioEm, Status) "
        "VALUES (2, (SELECT Id FROM Planos WHERE AcademiaId = 1 AND Nome = N'Equilíbrio'), '2026-09-23T07:52:00', 1);",
        "    DECLARE @mariana int = SCOPE_IDENTITY();",
        "    INSERT INTO Mensalidades (AssinaturaId, Competencia, Vencimento, Valor, Status, PagaEm, FormaPagamento) VALUES",
        "    (@mariana, '2026-09-01', '2026-09-23', 79.90, 2, '2026-09-23T07:55:13', N'Cartão de crédito (final 4444)'),",
        "    (@mariana, '2026-10-01', '2026-10-23', 79.90, 2, '2026-10-22T21:14:02', N'Cartão de crédito (final 4444)'),",
        "    (@mariana, '2026-11-01', '2026-11-23', 79.90, 3, NULL, NULL);",
        "END",
    ]
    mariana = {
        "limite_semanal": 2, "dias_por_semana": 2, "faixa": "manha_cedo", "faixa_secundaria": "manha",
        "constancia": 0.9,
    }
    acessos = gerar_acessos(
        "Mariana Valida Souza", mariana, ACADEMIAS[0]["catracas"],
        date(2026, 9, 24), hoje - timedelta(days=1), hoje, agora, sempre_sai=True,
    )
    partes.append("DECLARE @a int = 2;")
    partes.append(sql_acessos(1, acessos))
    partes.append("GO")

    return "\n".join(partes)


def sql_carga_completa(hoje, agora):
    emails = {linha[0] for linha in consultar("SELECT Email FROM Usuarios;")}
    cpfs = {linha[0] for linha in consultar("SELECT Cpf FROM Alunos;")}

    partes = [
        "SET XACT_ABORT ON;",
        "SET NOCOUNT ON;",
        "BEGIN TRANSACTION;",
        sql_plataforma(hoje),
        "GO",
        sql_alunos_existentes(hoje, agora),
    ]

    total = 0
    for academia in ACADEMIAS:
        situacoes = [s for s, quantidade in academia["situacoes"].items() for _ in range(quantidade)]
        random.shuffle(situacoes)
        pessoas = gerar_pessoas(len(situacoes), emails, cpfs)
        limite = academia["fim_operacao"] or hoje

        for pessoa, situacao in zip(pessoas, situacoes):
            plano = planejar_aluno(academia, situacao, hoje)
            plano["amigo"] = academia["id"] == 1 and plano["plano"] == "Livre"
            assinatura, mensalidades, fim_dos_acessos = montar_financeiro(plano, limite)

            if situacao == "SemPlano":
                plano["ativo"] = random.random() > 0.35

            nascimento = date(hoje.year - random.choice(range(16, 66)), random.randint(1, 12), random.randint(1, 28))
            criado = datetime.combine(plano["entrada"], time(random.randint(7, 21), random.randint(0, 59)))
            telefone = f"({academia['ddd']}) 99{random.randint(100, 999)}-{random.randint(1000, 9999)}"

            partes.append(
                "INSERT INTO Alunos (Nome, Cpf, Email, Telefone, DataNascimento, QrToken, Ativo, CriadoEm, AcademiaId) VALUES "
                f"({texto(pessoa['nome'])}, {texto(pessoa['cpf'])}, {texto(pessoa['email'])}, {texto(telefone)}, "
                f"{data_sql(nascimento)}, NEWID(), {1 if plano['ativo'] else 0}, {data_sql(criado)}, {academia['id']});"
            )
            partes.append("DECLARE @a int = SCOPE_IDENTITY();")
            partes.append(
                "INSERT INTO Usuarios (Nome, Email, SenhaHash, Perfil, AlunoId, Ativo, CriadoEm, AcademiaId) "
                f"SELECT {texto(pessoa['nome'])}, {texto(pessoa['email'])}, SenhaHash, 3, @a, {1 if plano['ativo'] else 0}, "
                f"{data_sql(criado)}, {academia['id']} FROM Usuarios WHERE Email = {texto(EMAIL_SENHA_MODELO)};"
            )

            if assinatura:
                inicio = criado + timedelta(minutes=random.randint(4, 40))
                partes.append(
                    "INSERT INTO Assinaturas (AlunoId, PlanoId, InicioEm, Status, BloqueadaEm, MotivoBloqueio, CanceladaEm) VALUES "
                    f"(@a, (SELECT Id FROM Planos WHERE AcademiaId = {academia['id']} AND Nome = {texto(plano['plano'])}), "
                    f"{data_sql(inicio)}, {assinatura['status']}, {data_sql(assinatura['bloqueada_em'])}, "
                    f"{texto(assinatura['motivo'])}, {data_sql(assinatura['cancelada_em'])});"
                )
                partes.append("DECLARE @s int = SCOPE_IDENTITY();")
                linhas = [
                    f"(@s, {data_sql(competencia)}, {data_sql(vencimento)}, {plano['preco']:.2f}, {status}, "
                    f"{data_sql(paga_em)}, {texto(forma)})"
                    for competencia, vencimento, status, paga_em, forma in mensalidades
                ]
                partes.append(
                    "INSERT INTO Mensalidades (AssinaturaId, Competencia, Vencimento, Valor, Status, PagaEm, FormaPagamento) VALUES\n"
                    + ",\n".join(linhas) + ";"
                )

                if fim_dos_acessos:
                    inicio_acessos = max(plano["entrada"], hoje - timedelta(days=DIAS_DE_HISTORICO))
                    acessos = gerar_acessos(
                        pessoa["nome"], plano, academia["catracas"], inicio_acessos,
                        min(fim_dos_acessos, limite), hoje, agora,
                    )
                    if assinatura["status"] == 2:
                        for _ in range(random.randint(1, 3)):
                            tentativa = assinatura["bloqueada_em"] + timedelta(
                                days=random.randint(0, 6), hours=random.randint(1, 14), minutes=random.randint(0, 59))
                            if tentativa <= agora:
                                acessos.append((tentativa, sortear(academia["catracas"]), 1, 2, NEGADO_BLOQUEIO, True))
                    partes.append(sql_acessos(academia["id"], acessos))

            partes.append("GO")
            total += 1

    partes.append("COMMIT TRANSACTION;")
    partes.append("GO")
    return "\n".join(partes), total


def carga_completa(args):
    agora = datetime.now()
    hoje = agora.date()

    existentes = int(consultar("SELECT COUNT(*) FROM Alunos;")[0][0])
    if existentes > 20 and not args.forcar:
        sys.exit(
            f"O banco já possui {existentes} alunos; a carga fictícia parece já ter sido aplicada. "
            "Use --forcar para adicionar outro lote ou --hoje para gerar apenas o movimento de hoje."
        )

    random.seed(args.semente)
    sql, total = sql_carga_completa(hoje, agora)

    if args.sql:
        with open(args.sql, "w", encoding="utf-8") as arquivo:
            arquivo.write(sql)
        print(f"SQL gravado em {args.sql} (nada foi aplicado).")
        return

    executar_sql(sql)
    resumo = consultar(
        "SELECT (SELECT COUNT(*) FROM Alunos), (SELECT COUNT(*) FROM Assinaturas), "
        "(SELECT COUNT(*) FROM Mensalidades), (SELECT COUNT(*) FROM RegistrosAcesso), (SELECT COUNT(*) FROM Faturas);"
    )[0]
    print(f"Carga aplicada: {total} alunos novos.")
    print(f"Totais no banco: {resumo[0]} alunos, {resumo[1]} assinaturas, {resumo[2]} mensalidades, "
          f"{resumo[3]} registros de acesso, {resumo[4]} faturas.")


def momento_de_referencia(args):
    return datetime.fromisoformat(args.agora) if args.agora else datetime.now()


def alunos_com_plano_ativo():
    return [
        (int(aluno_id), int(academia_id), nome, int(limite), amigo)
        for aluno_id, academia_id, nome, limite, amigo in consultar(
            "SELECT a.Id, a.AcademiaId, a.Nome, ISNULL(p.AcessosPorSemana, 0), p.PermiteAmigoTreino "
            "FROM Alunos a "
            "JOIN Assinaturas s ON s.AlunoId = a.Id AND s.Status = 1 "
            "JOIN Planos p ON p.Id = s.PlanoId "
            "JOIN Academias ac ON ac.Id = a.AcademiaId AND ac.Status = 2 "
            "WHERE a.Ativo = 1;"
        )
    ]


def catracas_ativas():
    catracas = {}
    for academia_id, codigo in consultar("SELECT AcademiaId, Codigo FROM Catracas WHERE Ativa = 1;"):
        catracas.setdefault(int(academia_id), []).append((codigo, 1.0))
    return catracas


def dias_ja_treinados(desde):
    treinos = {}
    for aluno_id, dia in consultar(
        "SELECT DISTINCT AlunoId, CONVERT(varchar(10), DataHora, 23) FROM RegistrosAcesso "
        f"WHERE AlunoId IS NOT NULL AND Resultado = 1 AND Sentido = 1 AND DataHora >= {data_sql(desde)};"
    ):
        treinos.setdefault(int(aluno_id), set()).add(datetime.strptime(dia, "%Y-%m-%d").date())
    return treinos


def movimento_do_dia(dia, agora, alunos, catracas, treinos):
    fim_de_semana = dia.weekday() >= 5
    semana = dia.isocalendar()[:2]
    partes = []
    entradas = presentes = 0

    for aluno_id, academia_id, nome, limite, amigo in alunos:
        dias_do_aluno = treinos.setdefault(aluno_id, set())
        if dia in dias_do_aluno or academia_id not in catracas:
            continue
        if limite and sum(1 for d in dias_do_aluno if d.isocalendar()[:2] == semana) >= limite:
            continue

        chance = {0: 0.62, 1: 0.14, 2: 0.28}.get(limite, 0.4) * (0.45 if fim_de_semana else 1.0)
        if random.random() > chance:
            continue

        faixa = sortear([(n, p) for n, p, _, _ in FAIXAS])
        entrada = datetime.combine(dia, horario_na_faixa(faixa, dia.weekday()))
        if entrada > agora:
            continue

        registros = [(entrada, sortear(catracas[academia_id]), 1, 1, None, True)]
        if amigo == "1" and random.random() < 0.06:
            registros.append((entrada, sortear(catracas[academia_id]), 1, 1, f"Convidado (Amigo do Treino) de {nome}", False))

        saida = entrada + timedelta(minutes=max(35, min(140, random.gauss(76, 18))))
        if saida <= agora:
            registros.append((saida, sortear(catracas[academia_id]), 2, 1, None, True))
        else:
            presentes += 1

        dias_do_aluno.add(dia)
        entradas += 1
        partes.append(sql_acessos(academia_id, registros, variavel_aluno=str(aluno_id)))

    return partes, entradas, presentes


def movimento_de_hoje(args):
    agora = momento_de_referencia(args)
    hoje = agora.date()
    random.seed()

    partes, entradas, presentes = movimento_do_dia(
        hoje, agora, alunos_com_plano_ativo(), catracas_ativas(), dias_ja_treinados(hoje - timedelta(days=7)))

    if entradas == 0:
        print(f"Nenhuma entrada nova para hoje até {agora:%H:%M}.")
        return

    executar_sql("SET NOCOUNT ON;\n" + "\n".join(partes))
    print(f"Movimento de hoje: {entradas} entradas até {agora:%H:%M}, {presentes} alunos ainda dentro.")


def atualizar_movimento(args):
    agora = momento_de_referencia(args)
    hoje = agora.date()
    random.seed()

    ultimo = consultar("SELECT ISNULL(CONVERT(varchar(10), MAX(DataHora), 23), '') FROM RegistrosAcesso;")
    ultimo_dia = datetime.strptime(ultimo[0][0], "%Y-%m-%d").date() if ultimo and ultimo[0][0] else hoje
    inicio = min(hoje, max(ultimo_dia + timedelta(days=1), hoje - timedelta(days=DIAS_DE_HISTORICO)))

    alunos = alunos_com_plano_ativo()
    catracas = catracas_ativas()
    treinos = dias_ja_treinados(inicio - timedelta(days=7))

    partes = ["SET NOCOUNT ON;"]
    dias = entradas_passadas = 0
    dia = inicio
    while dia < hoje:
        fim_do_dia = datetime.combine(dia, time(23, 59, 59))
        novas, entradas, _ = movimento_do_dia(dia, fim_do_dia, alunos, catracas, treinos)
        partes += novas
        entradas_passadas += entradas
        dias += 1
        dia += timedelta(days=1)

    novas, entradas_hoje, presentes = movimento_do_dia(hoje, agora, alunos, catracas, treinos)
    partes += novas

    if len(partes) > 1:
        executar_sql("\n".join(partes))

    if dias:
        print(f"Dias sem movimento preenchidos: {dias} ({entradas_passadas} entradas).")
    print(f"Movimento de hoje: {entradas_hoje} entradas até {agora:%H:%M}, {presentes} alunos ainda dentro.")


def quitar_pendencias(args):
    agora = momento_de_referencia(args)
    sql = "\n".join([
        "SET NOCOUNT ON;",
        "EXEC dbo.sp_GerarMensalidades;",
        "UPDATE m SET Status = 2, FormaPagamento = N'Pix (app)', "
        f"PagaEm = CASE WHEN DATEADD(HOUR, 8 + ABS(CHECKSUM(NEWID())) % 13, CAST(m.Vencimento AS datetime2)) > {data_sql(agora)} "
        f"THEN {data_sql(agora)} ELSE DATEADD(HOUR, 8 + ABS(CHECKSUM(NEWID())) % 13, CAST(m.Vencimento AS datetime2)) END "
        "FROM Mensalidades m JOIN Assinaturas s ON s.Id = m.AssinaturaId JOIN Alunos al ON al.Id = s.AlunoId "
        f"WHERE al.AcademiaId IN (1, 2) AND (s.Status = 1 OR (s.Status = 2 AND s.BloqueadaEm >= {data_sql(INICIO_DA_BASE)})) "
        f"AND s.AlunoId <> {ALUNA_INADIMPLENTE_DEMO} AND (s.AlunoId * 37) % 10 <> 3 "
        f"AND m.Status IN (1, 3) AND m.Vencimento <= {data_sql(agora.date())};",
        "DECLARE @mensalidades int = @@ROWCOUNT;",
        f"UPDATE Faturas SET Status = 2, PagaEm = {data_sql(agora)}, FormaPagamento = N'Pix (painel)' "
        f"WHERE AcademiaId IN (1, 2) AND Status IN (1, 3) AND Vencimento <= {data_sql(agora.date())};",
        "DECLARE @faturas int = @@ROWCOUNT;",
        "UPDATE Academias SET Status = 2, MotivoRejeicao = NULL WHERE Id IN (1, 2) AND Status = 4;",
        "EXEC dbo.sp_BloquearInadimplentes @DiasTolerancia = 5;",
        "PRINT CONCAT('mensalidades=', @mensalidades, ';faturas=', @faturas);",
    ])
    saida = executar_sql(sql, capturar=True)
    resumo = next((l for l in saida.splitlines() if l.startswith("mensalidades=")), "mensalidades=0;faturas=0")
    print(f"Pendências quitadas ({resumo.replace(';', ', ')}).")


def main():
    parser = argparse.ArgumentParser(description="Gera dados fictícios de demonstração para a plataforma Smartemia.")
    parser.add_argument("--hoje", action="store_true", help="gera apenas o movimento de hoje até a hora atual")
    parser.add_argument("--quitar", action="store_true",
                        help="quita as mensalidades já vencidas de 90%% dos alunos fictícios e as faturas das academias ativas")
    parser.add_argument("--preparar", action="store_true",
                        help="deixa a base pronta para demonstrar: quita pendências e preenche o movimento até agora")
    parser.add_argument("--forcar", action="store_true", help="aplica a carga mesmo se já houver alunos fictícios")
    parser.add_argument("--sql", metavar="ARQUIVO", help="grava o SQL em arquivo sem aplicar no banco")
    parser.add_argument("--semente", type=int, default=2026, help="semente do gerador aleatório")
    parser.add_argument("--agora", metavar="AAAA-MM-DDTHH:MM", help="horário de referência (padrão: relógio do computador)")
    args = parser.parse_args()

    if args.preparar:
        quitar_pendencias(args)
        atualizar_movimento(args)
    elif args.hoje or args.quitar:
        if args.quitar:
            quitar_pendencias(args)
        if args.hoje:
            movimento_de_hoje(args)
    else:
        carga_completa(args)


if __name__ == "__main__":
    main()
