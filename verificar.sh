#!/usr/bin/env bash

cd "$(dirname "$0")" || exit 1

[ -x /usr/local/share/dotnet/dotnet ] && PATH="$PATH:/usr/local/share/dotnet"
[ -d "$HOME/.dotnet" ] && PATH="$PATH:$HOME/.dotnet"
[ -d /Applications/Docker.app/Contents/Resources/bin ] && PATH="$PATH:/Applications/Docker.app/Contents/Resources/bin"
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

ERROS=0
AVISOS=0
SO="$(uname -s)"
ARQ="$(uname -m)"

titulo() { printf "\n%s\n" "$1"; }
ok() { printf "  [ OK ]   %s\n" "$1"; }
aviso() { printf "  [AVISO]  %s\n" "$1"; AVISOS=$((AVISOS + 1)); }
falta() { printf "  [FALTA]  %s\n" "$1"; ERROS=$((ERROS + 1)); }
dica() { printf "           %s\n" "$1"; }
tem() { command -v "$1" >/dev/null 2>&1; }

porta_ocupada() {
    if tem lsof; then
        lsof -nP -iTCP:"$1" -sTCP:LISTEN >/dev/null 2>&1
    else
        (exec 3<>"/dev/tcp/127.0.0.1/$1") >/dev/null 2>&1
    fi
}

python_disponivel() {
    for candidato in python3 python; do
        if tem "$candidato" && "$candidato" -c "import sys; sys.exit(0 if sys.version_info >= (3, 8) else 1)" >/dev/null 2>&1; then
            echo "$candidato"
            return 0
        fi
    done
    return 1
}

echo "=================================================="
echo " Smartemia - verificando o que precisa para rodar"
echo "=================================================="

titulo "Sistema"
case "$SO" in
    Darwin)
        if [ "$ARQ" = "arm64" ]; then
            ok "macOS $(sw_vers -productVersion 2>/dev/null) em Apple Silicon (M1/M2/M3/M4)"
        else
            ok "macOS $(sw_vers -productVersion 2>/dev/null) em Intel"
        fi
        ;;
    Linux) ok "Linux ($ARQ)" ;;
    *) ok "$SO ($ARQ) - no Windows o mais fácil é usar o verificar.bat" ;;
esac

titulo "Docker (roda o banco SQL Server)"
if tem docker; then
    ok "Docker instalado ($(docker --version 2>/dev/null | sed 's/Docker version //; s/,.*//'))"
    if docker compose version >/dev/null 2>&1; then
        ok "docker compose disponível"
    else
        falta "docker compose não encontrado"
        dica "Ele vem junto com o Docker Desktop. Atualize o Docker Desktop."
    fi
    if docker info >/dev/null 2>&1; then
        ok "Docker está aberto e rodando"
        MEMORIA=$(docker info --format '{{.MemTotal}}' 2>/dev/null)
        if [ -n "$MEMORIA" ] && [ "$MEMORIA" -lt 2000000000 ] 2>/dev/null; then
            aviso "O Docker está com menos de 2 GB de memória, e o SQL Server precisa de pelo menos 2 GB"
            dica "Docker Desktop > Settings > Resources > Memory: coloque 4 GB se der."
        fi
    else
        if [ "$SO" = "Darwin" ]; then
            aviso "O Docker Desktop está instalado, mas fechado (o iniciar.sh tenta abrir sozinho)"
        else
            aviso "O Docker está instalado, mas não está rodando"
            dica "No Linux: sudo systemctl start docker"
        fi
    fi
else
    falta "Docker não encontrado"
    dica "Baixe o Docker Desktop: https://www.docker.com/products/docker-desktop/"
    [ "$SO" = "Darwin" ] && dica "Ou, se usar Homebrew: brew install --cask docker"
fi

if [ "$SO" = "Darwin" ] && [ "$ARQ" = "arm64" ]; then
    titulo "Apple Silicon (o SQL Server só existe para Intel e roda emulado)"
    if /usr/bin/pgrep -q oahd 2>/dev/null || arch -x86_64 /usr/bin/true >/dev/null 2>&1; then
        ok "Rosetta 2 instalado"
    else
        falta "Rosetta 2 não está instalado"
        dica "Rode no Terminal: softwareupdate --install-rosetta --agree-to-license"
    fi
    ROSETTA_DESLIGADO=0
    for arquivo in "$HOME/Library/Group Containers/group.com.docker/settings-store.json" "$HOME/Library/Group Containers/group.com.docker/settings.json"; do
        if [ -f "$arquivo" ] && grep -qiE '"usevirtualizationframework(rosetta)?" *: *false' "$arquivo"; then
            ROSETTA_DESLIGADO=1
        fi
    done
    if [ "$ROSETTA_DESLIGADO" = "1" ]; then
        aviso "A emulação com Rosetta está desligada no Docker Desktop"
        dica "Docker Desktop > Settings > General: marque \"Use Virtualization Framework\" e"
        dica "\"Use Rosetta for x86_64/amd64 emulation on Apple Silicon\", depois Apply & Restart"
    else
        ok "Emulação do Docker (Rosetta) não está desligada"
    fi
fi

titulo ".NET SDK 9 (roda a API e os dois painéis)"
if tem dotnet; then
    if dotnet --list-sdks 2>/dev/null | grep -q '^9\.'; then
        ok ".NET SDK $(dotnet --list-sdks | grep '^9\.' | tail -1 | cut -d' ' -f1)"
    else
        falta ".NET está instalado, mas falta o SDK 9"
        dica "SDKs encontrados: $(dotnet --list-sdks 2>/dev/null | cut -d' ' -f1 | tr '\n' ' ')"
        dica "Baixe o SDK 9: https://dotnet.microsoft.com/download/dotnet/9.0"
    fi
else
    falta ".NET SDK 9 não encontrado"
    dica "Baixe o SDK 9: https://dotnet.microsoft.com/download/dotnet/9.0"
    [ "$SO" = "Darwin" ] && dica "Se acabou de instalar, feche e abra o Terminal de novo."
fi

titulo "Python 3 (serve os apps web e atualiza os dados de demonstração)"
PY=$(python_disponivel)
if [ -n "$PY" ]; then
    ok "$($PY --version 2>&1)"
else
    falta "Python 3.8 ou mais novo não encontrado"
    if [ "$SO" = "Darwin" ]; then
        dica "No Mac, rode: xcode-select --install (já instala o python3)"
        dica "Ou baixe em https://www.python.org/downloads/"
    else
        dica "Baixe em https://www.python.org/downloads/"
    fi
fi

titulo "Outras ferramentas"
if tem curl; then ok "curl"; else falta "curl não encontrado (usado para saber se a API subiu)"; fi
if tem flutter; then
    ok "Flutter (opcional, só para recompilar os apps)"
else
    ok "Flutter não instalado - tudo bem, os apps já vão compilados na pasta build/web"
fi

titulo "Arquivos do projeto"
for app in smartemia_app smartemia_vitrine; do
    if [ -f "mobile/$app/build/web/index.html" ]; then
        ok "Build web de $app"
    else
        falta "Build web de $app não encontrado (mobile/$app/build/web)"
        dica "Baixe o repositório completo de novo ou gere com: flutter build web --no-web-resources-cdn"
    fi
done
if [ -f db/backup/smartemia.bak ]; then
    ok "Backup do banco com os dados de demonstração"
else
    aviso "Backup do banco não encontrado (db/backup/smartemia.bak); o sistema sobe com o banco vazio"
fi

titulo "Portas"
PORTAS_OCUPADAS=""
for porta in 1433 5080 5090 5100 8123 8124 8125; do
    if porta_ocupada "$porta"; then
        if [ "$porta" = "1433" ] && docker ps --format '{{.Names}}' 2>/dev/null | grep -qx smartemia-sql; then
            continue
        fi
        PORTAS_OCUPADAS="$PORTAS_OCUPADAS $porta"
    fi
done
if [ -z "$PORTAS_OCUPADAS" ]; then
    ok "Portas 1433, 5080, 5090, 5100, 8123, 8124 e 8125 livres"
else
    aviso "Porta(s) em uso:$PORTAS_OCUPADAS"
    dica "Se for o próprio Smartemia rodando, use: bash parar.sh"
fi

titulo "Espaço e internet"
LIVRE_KB=$(df -Pk . 2>/dev/null | awk 'NR==2 {print $4}')
if [ -n "$LIVRE_KB" ] && [ "$LIVRE_KB" -lt 5000000 ] 2>/dev/null; then
    aviso "Menos de 5 GB livres no disco (a imagem do SQL Server e a compilação ocupam uns 3 GB)"
else
    ok "Espaço em disco suficiente"
fi
PRECISA_INTERNET=0
docker image inspect mcr.microsoft.com/mssql/server:2022-latest >/dev/null 2>&1 || PRECISA_INTERNET=1
[ -d "$HOME/.nuget/packages/microsoft.entityframeworkcore" ] || PRECISA_INTERNET=1
if [ "$PRECISA_INTERNET" = "1" ]; then
    if tem curl && curl -s -m 8 -o /dev/null https://api.nuget.org/v3/index.json; then
        ok "Internet ok (a primeira execução baixa a imagem do banco e os pacotes do .NET)"
    else
        aviso "Sem internet: a primeira execução precisa baixar a imagem do banco (~1,5 GB) e os pacotes do .NET"
    fi
else
    ok "Imagem do banco e pacotes do .NET já baixados (funciona sem internet)"
fi

echo
echo "=================================================="
if [ "$ERROS" -gt 0 ]; then
    echo " Falta(m) $ERROS item(ns). Instale o que está marcado como"
    echo " [FALTA] e rode este verificador de novo."
    echo "=================================================="
    exit 1
fi
if [ "$AVISOS" -gt 0 ]; then
    echo " Tudo o que é obrigatório está instalado ($AVISOS aviso(s) acima)."
else
    echo " Tudo certo!"
fi
echo " Para subir o sistema: bash iniciar.sh"
echo "=================================================="
exit 0
