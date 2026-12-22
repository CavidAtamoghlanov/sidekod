# Yayım faylı: Windows üçün tək exe (içində .NET, quraşdırma lazım deyil) -> cixis\SideKod-<versiya>-win-x64.exe
# İşlətmə: powershell -NoProfile -ExecutionPolicy Bypass -File paket.ps1
$ErrorActionPreference = 'Stop'
$versiya = ([xml](Get-Content "$PSScriptRoot\SideKod.csproj")).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
$muveqqeti = Join-Path $PSScriptRoot 'cixis\win-x64'
dotnet publish "$PSScriptRoot\SideKod.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o $muveqqeti --nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'Yığılmadı' }
$son = Join-Path $PSScriptRoot "cixis\SideKod-$versiya-win-x64.exe"
Copy-Item -Force (Join-Path $muveqqeti 'SideKod.exe') $son
$hash = (Get-FileHash $son -Algorithm SHA256).Hash.ToLower()
"$hash  SideKod-$versiya-win-x64.exe" | Set-Content -Encoding ascii "$son.sha256"
"Hazırdır: $son ($([math]::Round((Get-Item $son).Length / 1MB, 1)) MB)"
"SHA256: $hash"
