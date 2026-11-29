$ErrorActionPreference = 'SilentlyContinue'
Set-Location -Path $PSScriptRoot
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'

$script:Erros = 0
$script:Avisos = 0

function Titulo($texto) { Write-Host ""; Write-Host $texto }
function Ok($texto) { Write-Host "  [ OK ]   $texto" -ForegroundColor Green }
function Aviso($texto) { Write-Host "  [AVISO]  $texto" -ForegroundColor Yellow; $script:Avisos++ }
function Falta($texto) { Write-Host "  [FALTA]  $texto" -ForegroundColor Red; $script:Erros++ }
function Dica($texto) { Write-Host "           $texto" }
function Tem($comando) { [bool](Get-Command $comando -ErrorAction SilentlyContinue) }

Write-Host "=================================================="
Write-Host " Smartemia - verificando o que precisa para rodar"
Write-Host "=================================================="

Titulo "Sistema"
$versao = (Get-CimInstance Win32_OperatingSystem).Caption
Ok "$versao"

Titulo "Docker (roda o banco SQL Server)"
if (Tem docker) {
    Ok ("Docker instalado (" + ((docker --version) -replace 'Docker version ', '' -replace ',.*', '') + ")")
    docker compose version *> $null
    if ($LASTEXITCODE -eq 0) { Ok "docker compose disponivel" }
    else { Falta "docker compose nao encontrado"; Dica "Ele vem junto com o Docker Desktop. Atualize o Docker Desktop." }
    docker info *> $null
    if ($LASTEXITCODE -eq 0) {
        Ok "Docker esta aberto e rodando"
        $memoria = [int64](docker info --format '{{.MemTotal}}')
        if ($memoria -gt 0 -and $memoria -lt 2000000000) {
            Aviso "O Docker esta com menos de 2 GB de memoria, e o SQL Server precisa de pelo menos 2 GB"
        }
    } else {
        Aviso "O Docker Desktop esta instalado, mas fechado (o iniciar.bat tenta abrir sozinho)"
    }
} else {
    Falta "Docker nao encontrado"
    Dica "Baixe o Docker Desktop: https://www.docker.com/products/docker-desktop/"
}

Titulo ".NET SDK 9 (roda a API e os dois paineis)"
if (Tem dotnet) {
    $sdks = dotnet --list-sdks
    $sdk9 = $sdks | Where-Object { $_ -match '^9\.' } | Select-Object -Last 1
    if ($sdk9) { Ok (".NET SDK " + ($sdk9 -split ' ')[0]) }
    else {
        Falta ".NET esta instalado, mas falta o SDK 9"
        Dica "Baixe o SDK 9: https://dotnet.microsoft.com/download/dotnet/9.0"
    }
} else {
    Falta ".NET SDK 9 nao encontrado"
    Dica "Baixe o SDK 9: https://dotnet.microsoft.com/download/dotnet/9.0"
}

Titulo "Python 3 (serve os apps web e atualiza os dados de demonstracao)"
$python = $null
foreach ($candidato in @('python', 'py')) {
    if (Tem $candidato) {
        $argumentos = @('-c', 'import sys; print(sys.version.split()[0]); sys.exit(0 if sys.version_info >= (3, 8) else 1)')
        if ($candidato -eq 'py') { $argumentos = @('-3') + $argumentos }
        $saida = & $candidato @argumentos 2>$null
        if ($LASTEXITCODE -eq 0 -and $saida) { $python = "Python $saida"; break }
    }
}
if ($python) { Ok $python }
else {
    Falta "Python 3.8 ou mais novo nao encontrado"
    Dica "Baixe em https://www.python.org/downloads/ e marque 'Add python.exe to PATH' na instalacao."
}

Titulo "Outras ferramentas"
if (Tem curl.exe) { Ok "curl" } else { Falta "curl nao encontrado (vem no Windows 10 e 11)" }
if (Tem flutter) { Ok "Flutter (opcional, so para recompilar os apps)" }
else { Ok "Flutter nao instalado - tudo bem, os apps ja vao compilados na pasta build/web" }

Titulo "Arquivos do projeto"
foreach ($app in @('smartemia_app', 'smartemia_vitrine')) {
    if (Test-Path "mobile\$app\build\web\index.html") { Ok "Build web de $app" }
    else { Falta "Build web de $app nao encontrado (mobile\$app\build\web)" }
}
if (Test-Path "db\backup\smartemia.bak") { Ok "Backup do banco com os dados de demonstracao" }
else { Aviso "Backup do banco nao encontrado (db\backup\smartemia.bak); o sistema sobe com o banco vazio" }

Titulo "Portas"
$ocupadas = @()
$containerRodando = (docker ps --format '{{.Names}}') -contains 'smartemia-sql'
foreach ($porta in @(1433, 5080, 5090, 5100, 8123, 8124, 8125)) {
    if (Get-NetTCPConnection -LocalPort $porta -State Listen -ErrorAction SilentlyContinue) {
        if ($porta -eq 1433 -and $containerRodando) { continue }
        $ocupadas += $porta
    }
}
if ($ocupadas.Count -eq 0) { Ok "Portas 1433, 5080, 5090, 5100, 8123, 8124 e 8125 livres" }
else {
    Aviso ("Porta(s) em uso: " + ($ocupadas -join ', '))
    Dica "Se for o proprio Smartemia rodando, use o parar.bat"
}

Titulo "Espaco e internet"
$disco = Get-PSDrive -Name ((Get-Location).Drive.Name)
if ($disco.Free -lt 5GB) { Aviso "Menos de 5 GB livres no disco (a imagem do SQL Server e a compilacao ocupam uns 3 GB)" }
else { Ok "Espaco em disco suficiente" }
docker image inspect mcr.microsoft.com/mssql/server:2022-latest *> $null
$precisaInternet = ($LASTEXITCODE -ne 0) -or -not (Test-Path "$env:USERPROFILE\.nuget\packages\microsoft.entityframeworkcore")
if ($precisaInternet) {
    curl.exe -s -m 8 -o NUL https://api.nuget.org/v3/index.json
    if ($LASTEXITCODE -eq 0) { Ok "Internet ok (a primeira execucao baixa a imagem do banco e os pacotes do .NET)" }
    else { Aviso "Sem internet: a primeira execucao precisa baixar a imagem do banco (~1,5 GB) e os pacotes do .NET" }
} else {
    Ok "Imagem do banco e pacotes do .NET ja baixados (funciona sem internet)"
}

Write-Host ""
Write-Host "=================================================="
if ($script:Erros -gt 0) {
    Write-Host " Falta(m) $($script:Erros) item(ns). Instale o que esta marcado como" -ForegroundColor Red
    Write-Host " [FALTA] e rode este verificador de novo." -ForegroundColor Red
    Write-Host "=================================================="
    exit 1
}
if ($script:Avisos -gt 0) { Write-Host " Tudo o que e obrigatorio esta instalado ($($script:Avisos) aviso(s) acima)." }
else { Write-Host " Tudo certo!" -ForegroundColor Green }
Write-Host " Para subir o sistema: iniciar.bat"
Write-Host "=================================================="
exit 0
