@echo off
setlocal
title Iniciando o Smartemia
set RAIZ=%~dp0
set LOGS=%RAIZ%.logs
set DOTNET_CLI_TELEMETRY_OPTOUT=1
set DOTNET_NOLOGO=1
set PYTHONIOENCODING=utf-8
cd /d "%RAIZ%"

call "%RAIZ%verificar.bat" sem-pausa
set VERIFICACAO=%ERRORLEVEL%
title Iniciando o Smartemia
if not "%VERIFICACAO%"=="0" (
    echo.
    echo Instale o que esta faltando e rode de novo.
    pause
    exit /b 1
)

set PY=
python -c "import sys; sys.exit(0 if sys.version_info >= (3, 8) else 1)" >nul 2>&1 && set "PY=python"
if not defined PY (
    py -3 -c "import sys; sys.exit(0 if sys.version_info >= (3, 8) else 1)" >nul 2>&1 && set "PY=py -3"
)

curl -s -o nul http://localhost:5080/health >nul 2>&1
if not errorlevel 1 (
    echo.
    echo A porta 5080 ja esta em uso. Parece que o Smartemia ja esta rodando; use o parar.bat antes.
    pause
    exit /b 1
)

if not exist "%LOGS%" mkdir "%LOGS%"

echo.
echo ==================================================
echo  Smartemia - subindo o sistema
echo ==================================================

echo.
echo [1/7] Docker
docker info >nul 2>&1
if errorlevel 1 (
    echo   Abrindo o Docker Desktop...
    start "" "C:\Program Files\Docker\Docker\Docker Desktop.exe"
)
set TENTATIVAS=0
:aguarda_docker
docker info >nul 2>&1
if errorlevel 1 (
    set /a TENTATIVAS+=1
    if %TENTATIVAS% GEQ 60 (
        echo ERRO: o Docker nao respondeu em 3 minutos. Abra o Docker Desktop, espere ficar pronto e rode de novo.
        pause
        exit /b 1
    )
    timeout /t 3 /nobreak >nul
    goto aguarda_docker
)
echo   Docker pronto.

echo.
echo [2/7] Banco de dados (SQL Server no Docker)
set SQLEXISTE=
for /f %%C in ('docker ps -a --filter "name=^smartemia-sql$" --format "{{.Names}}"') do set SQLEXISTE=%%C
if defined SQLEXISTE (
    echo   Container smartemia-sql ja existe, reaproveitando.
    docker start smartemia-sql >"%LOGS%\docker.log" 2>&1
) else (
    echo   Na primeira vez ele baixa a imagem do SQL Server ^(~1,5 GB^), pode demorar.
    docker compose -f "%RAIZ%infra\docker-compose.yml" up -d >"%LOGS%\docker.log" 2>&1
)
if errorlevel 1 (
    echo ERRO: nao consegui subir o container do banco. Veja %LOGS%\docker.log
    pause
    exit /b 1
)
set TENTATIVAS=0
:aguarda_sql
set SQLSTATUS=
for /f %%H in ('docker inspect --format "{{.State.Health.Status}}" smartemia-sql 2^>nul') do set SQLSTATUS=%%H
if not "%SQLSTATUS%"=="healthy" (
    set /a TENTATIVAS+=1
    if %TENTATIVAS% GEQ 120 (
        echo ERRO: o SQL Server nao ficou pronto em 6 minutos. Rode "docker logs smartemia-sql" para ver o motivo.
        pause
        exit /b 1
    )
    timeout /t 3 /nobreak >nul
    goto aguarda_sql
)
echo   SQL Server pronto.

echo.
echo [3/7] Dados de demonstracao
set EXISTE=
for /f "usebackq" %%N in (`docker exec smartemia-sql /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "Smartemia@2026!" -h -1 -W -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.databases WHERE name = 'Smartemia'"`) do set EXISTE=%%N
if "%EXISTE%"=="0" if exist "%RAIZ%db\backup\smartemia.bak" (
    echo   Primeira execucao: restaurando o banco com os alunos de exemplo...
    docker cp "%RAIZ%db\backup\smartemia.bak" smartemia-sql:/var/opt/mssql/smartemia.bak >nul
    docker exec smartemia-sql /opt/mssql-tools18/bin/sqlcmd -C -b -S localhost -U sa -P "Smartemia@2026!" -Q "RESTORE DATABASE Smartemia FROM DISK = '/var/opt/mssql/smartemia.bak' WITH MOVE 'Smartemia' TO '/var/opt/mssql/data/Smartemia.mdf', MOVE 'Smartemia_log' TO '/var/opt/mssql/data/Smartemia_log.ldf', REPLACE" >"%LOGS%\restauracao.log" 2>&1
    if errorlevel 1 (
        echo ERRO: a restauracao do banco falhou. Veja %LOGS%\restauracao.log
        pause
        exit /b 1
    )
    echo   Banco restaurado.
    goto compilar
)
echo   Banco ja existe, mantendo os dados.

:compilar
echo.
echo [4/7] Compilando o backend (.NET)
echo   Na primeira vez ele baixa os pacotes do NuGet, pode levar alguns minutos.
dotnet build "%RAIZ%Smartemia.sln" >"%LOGS%\build.log" 2>&1
if errorlevel 1 (
    echo ERRO: a compilacao falhou. Veja %LOGS%\build.log
    pause
    exit /b 1
)
echo   Compilado.

echo.
echo [5/7] Subindo a API e os dois paineis (abrem em janelas separadas)
start "Smartemia API (5080)" /min cmd /k "cd /d %RAIZ% && dotnet run --no-build --project src\Smartemia.Api --urls http://0.0.0.0:5080"
start "Smartemia Painel Smartemia (5090)" /min cmd /k "cd /d %RAIZ% && dotnet run --no-build --project src\Smartemia.Admin --urls http://localhost:5090"
start "Smartemia Painel da academia (5100)" /min cmd /k "cd /d %RAIZ% && dotnet run --no-build --project src\Smartemia.Portal --urls http://0.0.0.0:5100"

echo.
echo [6/7] Servindo os aplicativos web e o leitor de catraca
start "Smartemia App do aluno (8123)" /min cmd /k "cd /d %RAIZ%mobile\smartemia_app\build\web && %PY% -m http.server 8123"
start "Smartemia Vitrine (8124)" /min cmd /k "cd /d %RAIZ%mobile\smartemia_vitrine\build\web && %PY% -m http.server 8124"
start "Smartemia Leitor de catraca (8125)" /min cmd /k "cd /d %RAIZ%tools\leitor-catraca && %PY% -m http.server 8125"

echo.
echo [7/7] Esperando tudo responder
set TENTATIVAS=0
:aguarda_api
curl -s http://localhost:5080/health 2>nul | find "Healthy" >nul 2>&1
if errorlevel 1 (
    set /a TENTATIVAS+=1
    if %TENTATIVAS% GEQ 100 (
        echo AVISO: a API nao respondeu em 5 minutos. Veja a janela "Smartemia API".
        goto resumo
    )
    timeout /t 3 /nobreak >nul
    goto aguarda_api
)
set TENTATIVAS=0
:aguarda_paineis
curl -s -o nul http://localhost:5100/login >nul 2>&1
if errorlevel 1 (
    set /a TENTATIVAS+=1
    if %TENTATIVAS% LSS 40 (
        timeout /t 2 /nobreak >nul
        goto aguarda_paineis
    )
)

echo   Atualizando os dados de exemplo ate hoje...
%PY% "%RAIZ%tools\dados-demo\gerar_dados_demo.py" --preparar >"%LOGS%\dados.log" 2>&1
if errorlevel 1 (
    echo   Aviso: nao consegui atualizar os dados de exemplo ^(veja %LOGS%\dados.log^). O sistema funciona mesmo assim.
) else (
    type "%LOGS%\dados.log"
)

:resumo
echo.
echo ==================================================
echo  TUDO NO AR
echo ==================================================
echo  Painel da academia .. http://localhost:5100   gestor@academiapulso.com.br / Gestor@123
echo  Painel Smartemia .... http://localhost:5090   admin@smartemia.com.br / Admin@123
echo  App do aluno ........ http://localhost:8123   carlos.teste@email.com / Senha@123
echo  Vitrine ............. http://localhost:8124
echo  Leitor de catraca ... http://localhost:8125
echo  API (Swagger) ....... http://localhost:5080/swagger
echo.
echo  As janelas minimizadas sao os servicos; nao feche enquanto estiver usando.
echo  Para desligar tudo: parar.bat
echo ==================================================
if /i not "%~1"=="--sem-navegador" (
    start http://localhost:5100
    start http://localhost:5090
    start http://localhost:8123
    start http://localhost:8124
    start http://localhost:8125
)
pause
