#!/usr/bin/env bash

cd "$(dirname "$0")" || exit 1
RAIZ="$(pwd)"

[ -x /usr/local/share/dotnet/dotnet ] && PATH="$PATH:/usr/local/share/dotnet"
[ -d "$HOME/.dotnet" ] && PATH="$PATH:$HOME/.dotnet"
[ -d /Applications/Docker.app/Contents/Resources/bin ] && PATH="$PATH:/Applications/Docker.app/Contents/Resources/bin"
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 PYTHONIOENCODING=utf-8 MSYS_NO_PATHCONV=1

SENHA_SA='Smartemia@2026!'
SQLCMD=/opt/mssql-tools18/bin/sqlcmd
LOGS="$RAIZ/.logs"
ABRIR_NAVEGADOR=1
[ "$1" = "--sem-navegador" ] && ABRIR_NAVEGADOR=0

passo() { printf "\n[%s] %s\n" "$1" "$2"; }
falhar() {
    printf "\nERRO: %s\n" "$1"
    [ -n "$2" ] && printf "Veja o log em: %s\n" "$2"
    exit 1
}
sql() { docker exec smartemia-sql "$SQLCMD" -C -S localhost -U sa -P "$SENHA_SA" "$@"; }
abrir() {
    if command -v open >/dev/null 2>&1; then open "$1"
    elif command -v xdg-open >/dev/null 2>&1; then xdg-open "$1" >/dev/null 2>&1
    fi
}
porta_ocupada() {
    if command -v lsof >/dev/null 2>&1; then
        lsof -nP -iTCP:"$1" -sTCP:LISTEN >/dev/null 2>&1
    else
        (exec 3<>"/dev/tcp/127.0.0.1/$1") >/dev/null 2>&1
    fi
}

bash verificar.sh || falhar "Instale o que está faltando e rode de novo."

for candidato in python3 python; do
    if command -v "$candidato" >/dev/null 2>&1 && "$candidato" -c "import sys; sys.exit(0 if sys.version_info >= (3, 8) else 1)" >/dev/null 2>&1; then
        PY="$candidato"
        break
    fi
done

if porta_ocupada 5080; then
    falhar "A porta 5080 já está em uso. Parece que o Smartemia já está rodando; use 'bash parar.sh' antes."
fi

mkdir -p "$LOGS"

echo
echo "=================================================="
echo " Smartemia - subindo o sistema"
echo "=================================================="

passo 1/7 "Docker"
if ! docker info >/dev/null 2>&1; then
    if [ "$(uname -s)" = "Darwin" ]; then
        echo "  Abrindo o Docker Desktop..."
        open -a Docker || falhar "Não consegui abrir o Docker Desktop. Abra ele manualmente e rode de novo."
    else
        falhar "O Docker não está rodando. Inicie o Docker e rode de novo."
    fi
    printf "  Esperando o Docker ficar pronto"
    for _ in $(seq 1 60); do
        docker info >/dev/null 2>&1 && break
        printf "."
        sleep 3
    done
    echo
    docker info >/dev/null 2>&1 || falhar "O Docker não respondeu em 3 minutos. Abra o Docker Desktop, espere ficar verde e rode de novo."
fi
echo "  Docker pronto."

passo 2/7 "Banco de dados (SQL Server no Docker)"
if docker ps -a --format '{{.Names}}' 2>/dev/null | grep -qx smartemia-sql; then
    echo "  Container smartemia-sql já existe, reaproveitando."
    docker start smartemia-sql >"$LOGS/docker.log" 2>&1 || falhar "Não consegui iniciar o container do banco." "$LOGS/docker.log"
else
    echo "  Na primeira vez ele baixa a imagem do SQL Server (~1,5 GB), pode demorar."
    docker compose -f infra/docker-compose.yml up -d >"$LOGS/docker.log" 2>&1 || falhar "Não consegui subir o container do banco." "$LOGS/docker.log"
fi
printf "  Esperando o SQL Server ficar pronto"
for _ in $(seq 1 120); do
    STATUS=$(docker inspect --format '{{.State.Health.Status}}' smartemia-sql 2>/dev/null)
    [ "$STATUS" = "healthy" ] && break
    printf "."
    sleep 3
done
echo
[ "$STATUS" = "healthy" ] || falhar "O SQL Server não ficou pronto em 6 minutos. Rode 'docker logs smartemia-sql' para ver o motivo."
echo "  SQL Server pronto."

passo 3/7 "Dados de demonstração"
EXISTE=$(sql -h -1 -W -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.databases WHERE name = 'Smartemia'" 2>/dev/null | tr -d '[:space:]')
if [ "$EXISTE" = "0" ] && [ -f db/backup/smartemia.bak ]; then
    echo "  Primeira execução: restaurando o banco com os alunos de exemplo..."
    docker cp db/backup/smartemia.bak smartemia-sql:/var/opt/mssql/smartemia.bak >/dev/null || falhar "Não consegui copiar o backup para o container."
    sql -b -Q "RESTORE DATABASE Smartemia FROM DISK = '/var/opt/mssql/smartemia.bak' WITH MOVE 'Smartemia' TO '/var/opt/mssql/data/Smartemia.mdf', MOVE 'Smartemia_log' TO '/var/opt/mssql/data/Smartemia_log.ldf', REPLACE" >"$LOGS/restauracao.log" 2>&1 \
        || falhar "A restauração do banco falhou." "$LOGS/restauracao.log"
    echo "  Banco restaurado."
else
    echo "  Banco já existe, mantendo os dados."
fi

passo 4/7 "Compilando o backend (.NET)"
echo "  Na primeira vez ele baixa os pacotes do NuGet, pode levar alguns minutos."
dotnet build Smartemia.sln >"$LOGS/build.log" 2>&1 || falhar "A compilação falhou." "$LOGS/build.log"
echo "  Compilado."

passo 5/7 "Subindo a API e os dois painéis"
nohup dotnet run --no-build --project "src/Smartemia.Api" --urls http://localhost:5080 >"$LOGS/api.log" 2>&1 &
nohup dotnet run --no-build --project "src/Smartemia.Admin" --urls http://localhost:5090 >"$LOGS/admin.log" 2>&1 &
nohup dotnet run --no-build --project "src/Smartemia.Portal" --urls http://localhost:5100 >"$LOGS/portal.log" 2>&1 &

passo 6/7 "Servindo os aplicativos web e o leitor de catraca"
nohup "$PY" -m http.server 8123 --bind 127.0.0.1 --directory "mobile/smartemia_app/build/web" >"$LOGS/app.log" 2>&1 &
nohup "$PY" -m http.server 8124 --bind 127.0.0.1 --directory "mobile/smartemia_vitrine/build/web" >"$LOGS/vitrine.log" 2>&1 &
nohup "$PY" -m http.server 8125 --bind 127.0.0.1 --directory "tools/leitor-catraca" >"$LOGS/leitor.log" 2>&1 &

passo 7/7 "Esperando tudo responder"
printf "  API"
for _ in $(seq 1 100); do
    curl -s http://localhost:5080/health 2>/dev/null | grep -q Healthy && break
    printf "."
    sleep 3
done
echo
curl -s http://localhost:5080/health 2>/dev/null | grep -q Healthy || falhar "A API não respondeu em 5 minutos." "$LOGS/api.log"
printf "  Painéis"
for _ in $(seq 1 60); do
    A=$(curl -s -o /dev/null -w '%{http_code}' http://localhost:5090/ 2>/dev/null)
    P=$(curl -s -o /dev/null -w '%{http_code}' http://localhost:5100/login 2>/dev/null)
    [ "$A" != "000" ] && [ "$P" != "000" ] && break
    printf "."
    sleep 2
done
echo

echo "  Atualizando os dados de exemplo até hoje..."
"$PY" tools/dados-demo/gerar_dados_demo.py --preparar >"$LOGS/dados.log" 2>&1 \
    && sed 's/^/  /' "$LOGS/dados.log" \
    || echo "  Aviso: não consegui atualizar os dados de exemplo (veja $LOGS/dados.log). O sistema funciona mesmo assim."

echo
echo "=================================================="
echo " TUDO NO AR"
echo "=================================================="
echo " Painel da academia .. http://localhost:5100   gestor@academiapulso.com.br / Gestor@123"
echo " Painel Smartemia .... http://localhost:5090   admin@smartemia.com.br / Admin@123"
echo " App do aluno ........ http://localhost:8123   carlos.teste@email.com / Senha@123"
echo " Vitrine ............. http://localhost:8124"
echo " Leitor de catraca ... http://localhost:8125"
echo " API (Swagger) ....... http://localhost:5080/swagger"
echo
echo " Os logs ficam na pasta .logs"
echo " Para desligar tudo: bash parar.sh"
echo "=================================================="

if [ "$ABRIR_NAVEGADOR" = "1" ]; then
    for url in http://localhost:5100 http://localhost:5090 http://localhost:8123 http://localhost:8124 http://localhost:8125; do
        abrir "$url"
    done
fi
