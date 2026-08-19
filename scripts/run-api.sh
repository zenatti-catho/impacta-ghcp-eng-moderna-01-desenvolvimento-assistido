#!/usr/bin/env bash
# Sobe a Api em modo Development na porta 5075 (já encaminhada pelo devcontainer),
# para testar manualmente pela Swagger UI no navegador.
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PORT="${PORT:-5075}"

echo "Subindo a Api em http://localhost:${PORT} (ambiente Development)..."
echo "Swagger UI: http://localhost:${PORT}/swagger/index.html"
echo "No Codespaces/devcontainer, abra a aba 'Ports' do VS Code para pegar a URL encaminhada da porta ${PORT}."
echo

ASPNETCORE_ENVIRONMENT=Development \
ASPNETCORE_URLS="http://0.0.0.0:${PORT}" \
dotnet run --project "${REPO_ROOT}/src/Api" --no-launch-profile
