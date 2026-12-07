#!/usr/bin/env bash
set -eu
# 需要先准备 TShock 的 libs 目录（TShockAPI.dll / TerrariaServer.dll / OTAPI.dll / Newtonsoft.Json.dll / GetText.dll）
LIBS="${TShockLibs:?用法: TShockLibs=/path/to/libs ./build.sh}"
dotnet build src/DeathDropPlugin/DeathDropPlugin.csproj -c Release -p:TShockLibs="$LIBS"
