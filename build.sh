#!/usr/bin/env bash
# Compiles the mod and puts it together with the files of mod/ into out/. Needs the .NET SDK, the game's DLLs and 0Harmony.dll.
# Usage: build.sh <Timberborn_Data/Managed> <folder with 0Harmony.dll>
set -euo pipefail
cd "$(dirname "$0")"
name=HousesAndDecorations; mod=out/$name
flags=(-c Release -v q -nologo "-p:TimberbornManagedDirectory=$1")
rm -rf out .out && mkdir -p $mod
dotnet build $name.csproj -o .out/main "${flags[@]}" "-p:TimberbornHarmonyDirectory=$2"
dotnet build stubs/ModSettings.Core.csproj -o .out/stub "${flags[@]}"
dotnet build optional/$name.ModSettings.csproj -o .out/opt "${flags[@]}" "-p:ModSettingsDirectory=$PWD/.out/stub" "-p:HousesAndDecorationsAssembly=$PWD/.out/main/$name.dll"
dotnet build removal/SafeRemoval.csproj -o .out/removal "${flags[@]}" -p:AssemblyName=$name.SafeRemoval "-p:StandInMap=$PWD/removal/standins.txt"
cp -r mod/. $mod/
cp .out/main/$name.dll .out/removal/$name.SafeRemoval.dll $mod/
cp .out/opt/$name.ModSettings.dll $mod/$name.ModSettings.bin   # not .dll: the game would load it without Mod Settings installed
