#!/bin/sh
# Local-only .NET environment: keeps all writes inside the project workspace.
R=$(cd "$(dirname "$0")" && pwd)
export HOME="$R/.dotnet-home" DOTNET_CLI_HOME="$R/.dotnet-home" TMPDIR="$R/.tmp"
export XDG_RUNTIME_DIR="$R/.run" DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
export PATH="$R/tools/dotnet-tools:$PATH"
exec "$@"
