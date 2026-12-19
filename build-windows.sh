#!/usr/bin/env bash
set -euo pipefail

# https://learn.microsoft.com/en-us/dotnet/core/rid-catalog
dotnet publish src/CNUC -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
dotnet publish src/CNUC -c Release -r win-arm64 --self-contained -p:PublishSingleFile=true
