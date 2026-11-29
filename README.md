# Smartemia

Projeto do PIM IV (Projeto Integrado Multidisciplinar) do curso de Análise e Desenvolvimento de Sistemas da UNIP, campus Araçatuba, 2026.

A Smartemia é uma empresa fictícia que a gente inventou para o trabalho. Ela vende para academias um sistema de catraca com QR Code: o aluno entra mostrando o QR Code do aplicativo, e quem está com a mensalidade atrasada é bloqueado automaticamente na catraca. A academia usada como exemplo é a Academia Pulso, de Araçatuba (também fictícia).

**Grupo:**

| Integrante | RA |
|---|---|
| Diogo Anthonyel Souza | R557EF7 |
| Gustavo Henrique de Almeida Santos Lins | H471141 |
| Heitor de Oliveira Mendes | H77EAE1 |
| Josué Alves de Jesus Calixto | R8639G8 |
| Matheus Guimarães da Silva | T449022 |

**Orientador:** Prof. Breno Oliveira.

---

## O que tem no projeto

| Parte | O que faz | Tecnologia |
|---|---|---|
| API | O "cérebro" do sistema: login, planos, pagamentos, regras da catraca | ASP.NET Core 9 (C#) |
| Painel da academia | Usado pelo dono e pela recepção: quem está treinando agora, alunos, estatísticas e financeiro | Blazor Server |
| Painel Smartemia | Uso interno da empresa: aprovar academias, ver o faturamento da plataforma | Blazor Server |
| App do aluno | Carteirinha com QR Code, plano, pagamento (Pix e cartão) e calendário de treinos | Flutter |
| App vitrine | Página da Smartemia onde a academia faz o cadastro | Flutter |
| Leitor de catraca | Página que lê o QR Code pela webcam, fazendo o papel da catraca | HTML e JavaScript |
| Banco de dados | Tabelas, procedures e triggers (o bloqueio automático é feito por elas) | SQL Server no Docker |

Os dois apps em Flutter já vão compilados para rodar no navegador, então não precisa instalar o Flutter para testar.

---

## Roda no Mac?

Roda, sim. O projeto funciona em **macOS** (tanto nos Macs com Intel quanto nos com chip Apple M1, M2, M3 ou M4), **Windows 10/11** e **Linux**.

Só um detalhe nos Macs com chip Apple: a Microsoft não tem uma versão do SQL Server para esse tipo de processador, então o Docker roda a versão para Intel usando o Rosetta (um emulador da própria Apple). Funciona normalmente, só fica um pouco mais lento para ligar na primeira vez. O verificador (explicado abaixo) confere se o Rosetta está instalado.

---

## O que precisa instalar

| Programa | Para que serve | Onde baixar |
|---|---|---|
| Docker Desktop | Roda o banco de dados (SQL Server) | https://www.docker.com/products/docker-desktop/ |
| .NET SDK 9 | Roda a API e os dois painéis | https://dotnet.microsoft.com/download/dotnet/9.0 |
| Python 3.8 ou mais novo | Serve os apps no navegador e atualiza os dados de exemplo | https://www.python.org/downloads/ |

Observações:

- **No Mac**, o Python 3 já vem junto com as ferramentas de linha de comando da Apple. Se ele não estiver instalado, é só rodar `xcode-select --install` no Terminal.
- **No Mac com chip Apple**, o Rosetta pode ser instalado com `softwareupdate --install-rosetta --agree-to-license`. No Docker Desktop, a opção *Settings > General > Use Rosetta for x86_64/amd64 emulation on Apple Silicon* precisa estar marcada (normalmente ela já vem marcada).
- **No Windows**, na instalação do Python marque a opção *Add python.exe to PATH*.
- Na **primeira vez** que roda, precisa de internet: o Docker baixa a imagem do SQL Server (uns 1,5 GB) e o .NET baixa os pacotes do projeto. Depois disso funciona sem internet.
- O Flutter **não** é necessário, a não ser que queira recompilar os apps.

---

## Como rodar (jeito rápido)

A gente fez dois scripts para facilitar:

- **verificar**: confere se está tudo instalado e, se faltar alguma coisa, mostra o que falta e o link para baixar.
- **iniciar**: roda o verificador, liga o banco, coloca os dados de exemplo, compila e sobe tudo, e no final abre as páginas no navegador.

> **Uso de IA:** usamos o Claude (assistente de IA da Anthropic) em duas partes do projeto: para gerar os dados fictícios de demonstração (o script `tools/dados-demo/gerar_dados_demo.py`) e para criar o verificador de dependências e o inicializador rápido, que confere o que precisa estar instalado e abre tudo de uma vez. Fizemos isso porque ficamos na dúvida se o professor teria todos os programas instalados e queríamos que o projeto fosse fácil de rodar em qualquer computador, já com dados para testar.

### No Mac (ou Linux)

1. Abra o **Terminal**.
2. Digite `cd ` (com um espaço depois), arraste a pasta do projeto para dentro do Terminal e aperte Enter.
3. Rode o verificador:
   ```bash
   bash verificar.sh
   ```
4. Se estiver tudo certo, suba o sistema:
   ```bash
   bash iniciar.sh
   ```
5. Para desligar tudo depois:
   ```bash
   bash parar.sh
   ```

Use sempre `bash` na frente, como está acima. Assim não precisa dar permissão de execução nos arquivos.

### No Windows

Dê dois cliques em:

1. `verificar.bat`: confere as dependências.
2. `iniciar.bat`: sobe tudo (abre algumas janelas minimizadas, que são os serviços; não feche elas enquanto estiver usando).
3. `parar.bat`: desliga tudo.

A primeira execução demora mais (de 2 a 10 minutos, dependendo da internet e do computador). As próximas levam menos de um minuto.

---

## Endereços e logins

Depois do `iniciar`, estas páginas ficam disponíveis:

| O que é | Endereço | Login |
|---|---|---|
| Painel da academia | http://localhost:5100 | gestor@academiapulso.com.br / Gestor@123 |
| Painel Smartemia | http://localhost:5090 | admin@smartemia.com.br / Admin@123 |
| App do aluno | http://localhost:8123 | carlos.teste@email.com / Senha@123 |
| App vitrine | http://localhost:8124 | não precisa |
| Leitor de catraca (webcam) | http://localhost:8125 | não precisa |
| API (documentação Swagger) | http://localhost:5080/swagger | token pelo `/api/auth/login` |

Outras contas que ajudam a testar:

| Conta | Senha | Situação |
|---|---|---|
| mariana.valida@email.com | Aluno@123 | Tem mensalidade vencida: dá para testar o pagamento por Pix ou cartão no app |
| rafaela.dias@email.com | Aluno@123 | Está bloqueada por atraso: a catraca nega a entrada até ela pagar |
| debora.almeida@email.com | Aluno@123 | Assinou um plano mas ainda não pagou a primeira mensalidade |
| helena.rocha@email.com | Aluno@123 | Não tem plano |
| recepcao@ferroforte.com.br | Recepcao@123 | Funcionário de outra academia (vê menos opções no painel) |

Todos os outros alunos de exemplo seguem o padrão `nome.sobrenome@email.com` com a senha `Aluno@123` (por exemplo, `leonardo.pereira@email.com`, que é o aluno que mais treina).

Para testar o pagamento com cartão, use o número **5555 5555 5555 4444**, qualquer validade futura e qualquer CVV. O pagamento é simulado, nenhum valor é cobrado de verdade.

---

## Sugestão do que testar

1. **Painel da academia** (5100): na tela inicial aparecem os alunos treinando agora; em *Estatísticas*, o horário de pico e os alunos que mais treinam; em *Financeiro*, quanto a academia recebeu em cada mês.
2. **App do aluno** (8123): entre como Carlos e veja a carteirinha. O QR Code muda a cada 30 segundos e só vale para uma passagem.
3. **Leitor de catraca** (8125): mostre o QR Code do app para a webcam. A entrada é liberada, e se mostrar o mesmo código de novo ela é negada. Se não tiver webcam, no app tem a opção de copiar o código e colar no leitor.
4. **Bloqueio automático**: entre no app como `rafaela.dias@email.com`. A carteirinha mostra que ela está bloqueada e a catraca nega. Pague a mensalidade pelo app e tente de novo: libera na hora.
5. **Painel Smartemia** (5090): veja as academias cadastradas, aprove a *Arena Fit* (que está pendente) e veja o financeiro da plataforma. O *Studio Vida Ativa* está suspenso por falta de pagamento.

---

## Sobre os dados de exemplo

O banco já vem com 79 alunos fictícios em três academias, com vários meses de mensalidades e uns três meses de entradas e saídas na catraca. Os nomes são inventados e os CPFs são gerados só para passar na validação. Esses dados foram gerados com a ajuda do Claude (veja a observação sobre uso de IA lá em cima).

Como as mensalidades vencem com o tempo (e o sistema bloqueia sozinho quem não paga), o `iniciar` roda o script `tools/dados-demo/gerar_dados_demo.py --preparar` toda vez que sobe o sistema. Ele:

- paga as mensalidades vencidas da maioria dos alunos de exemplo (uns 10% ficam devendo de propósito, para dar para ver o bloqueio);
- gera as entradas na catraca dos dias que passaram desde a última vez e do dia de hoje.

Assim os painéis sempre mostram dados recentes, não importa o dia em que o projeto for aberto.

Se quiser voltar o banco para o estado original:

```bash
docker compose -f infra/docker-compose.yml down -v
```

e rode o `iniciar` de novo (ele restaura o backup que está em `db/backup`).

---

## Rodando sem os scripts

Se preferir fazer na mão, um comando por terminal (a partir da pasta do projeto):

```bash
docker compose -f infra/docker-compose.yml up -d
dotnet run --project src/Smartemia.Api --urls http://localhost:5080
dotnet run --project src/Smartemia.Admin --urls http://localhost:5090
dotnet run --project src/Smartemia.Portal --urls http://localhost:5100
python3 -m http.server 8123 --directory mobile/smartemia_app/build/web
python3 -m http.server 8124 --directory mobile/smartemia_vitrine/build/web
python3 -m http.server 8125 --directory tools/leitor-catraca
```

Nesse caso o banco começa vazio: a API cria as tabelas e só as contas do administrador e do gestor da Pulso. Para ter os alunos de exemplo, o jeito mais fácil é rodar o `iniciar` pelo menos uma vez, porque ele restaura o backup que está em `db/backup`.

---

## Testes

```bash
dotnet test tests/Smartemia.Tests
```

São 53 testes de unidade das regras de negócio (bloqueio por atraso, limite de treinos por semana, validação de CPF e CNPJ, QR Code dinâmico, código Pix e outras).

---

## Estrutura das pastas

| Pasta | Conteúdo |
|---|---|
| `src/Smartemia.Domain` | Entidades e regras de negócio |
| `src/Smartemia.Application` | Casos de uso (assinar plano, pagar, liberar a catraca, estatísticas) |
| `src/Smartemia.Infrastructure` | Acesso ao banco com Entity Framework Core |
| `src/Smartemia.Api` | API REST com autenticação JWT |
| `src/Smartemia.Admin` | Painel interno da Smartemia |
| `src/Smartemia.Portal` | Painel da academia (conversa com a API) |
| `src/Smartemia.CatracaSim` | Simulador de catraca pelo terminal |
| `tests/Smartemia.Tests` | Testes de unidade |
| `mobile/smartemia_app` | App do aluno (Flutter) |
| `mobile/smartemia_vitrine` | App vitrine da Smartemia (Flutter) |
| `tools/leitor-catraca` | Leitor de QR Code pela webcam |
| `tools/dados-demo` | Script que gera e atualiza os dados de exemplo |
| `db/programabilidade` | Procedures, triggers e views do SQL Server |
| `db/backup` | Backup do banco com os dados de exemplo |
| `infra` | Arquivos do Docker Compose |
| `.github/workflows` | Pipeline de integração contínua (compila e roda os testes) |

---

## Problemas comuns

**"Docker não está rodando"**
Abra o Docker Desktop e espere ele terminar de carregar antes de rodar o `iniciar`. No Mac, o próprio script tenta abrir o Docker.

**Porta em uso**
Provavelmente o sistema já está ligado. Rode o `parar` e depois o `iniciar` de novo.

**O SQL Server não fica pronto (Mac com chip Apple)**
Confira se o Rosetta está instalado e se a opção do Rosetta está marcada no Docker Desktop (veja a seção *O que precisa instalar*). Também ajuda deixar pelo menos 4 GB de memória para o Docker em *Settings > Resources*.

**O leitor de catraca não abre a câmera**
O navegador pede permissão para usar a webcam; é só permitir. No Mac, pode ser preciso liberar o navegador em *Ajustes do Sistema > Privacidade e Segurança > Câmera*.

**Quero ver o que deu errado**
No Mac e no Linux, os logs de cada parte ficam na pasta `.logs` (por exemplo, `.logs/api.log`). No Windows, cada serviço tem a sua janela minimizada, e os logs da compilação e do banco também ficam na pasta `.logs`.

**Quero acessar o banco direto**
Servidor `localhost,1433`, usuário `sa`, senha `Smartemia@2026!`, banco `Smartemia`. Dá para abrir com o DBeaver ou com a extensão de SQL Server do VS Code.
