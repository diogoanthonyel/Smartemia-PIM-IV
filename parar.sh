#!/usr/bin/env bash

cd "$(dirname "$0")" || exit 1
[ -d /Applications/Docker.app/Contents/Resources/bin ] && PATH="$PATH:/Applications/Docker.app/Contents/Resources/bin"

echo "Desligando o Smartemia..."

for porta in 5080 5090 5100 8123 8124 8125; do
    if command -v lsof >/dev/null 2>&1; then
        PIDS=$(lsof -nP -t -iTCP:"$porta" -sTCP:LISTEN 2>/dev/null)
    elif command -v fuser >/dev/null 2>&1; then
        PIDS=$(fuser "$porta/tcp" 2>/dev/null)
    else
        PIDS=""
    fi
    [ -n "$PIDS" ] && kill $PIDS 2>/dev/null && echo "  porta $porta liberada"
done

if docker ps --format '{{.Names}}' 2>/dev/null | grep -qx smartemia-sql; then
    docker stop smartemia-sql >/dev/null && echo "  banco de dados parado (os dados continuam salvos)"
fi

echo "Pronto."
