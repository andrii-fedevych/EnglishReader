#!/usr/bin/env bash
# Запускає базу, бекенд і фронтенд. Зупинка: Ctrl+C (зупиняє бекенд і фронтенд).
set -e

ROOT="$(cd "$(dirname "$0")" && pwd)"

echo "▶ Бекенд: http://localhost:5051"
(cd "$ROOT/EnglishReader.Api" && dotnet run --launch-profile http) &
API_PID=$!

trap 'echo; echo "■ Зупиняю..."; kill $API_PID 2>/dev/null; pkill -P $API_PID 2>/dev/null; exit 0' INT TERM EXIT

cd "$ROOT/EnglishReader.Web"
[ -d node_modules ] || npm install
echo "▶ Фронтенд: http://localhost:5173"
npm run dev
