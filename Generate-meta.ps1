$ErrorActionPreference = "Stop"
$root = Get-Location

function New-Guid32 { [guid]::NewGuid().ToString("N") }

function Write-Meta($path, $kind) {
    $metaPath = "$path.meta"
    if (Test-Path $metaPath) { return }
    $guid = New-Guid32
    $content = switch ($kind) {
        "folder" {
@"
fileFormatVersion: 2
guid: $guid
folderAsset: yes
DefaultImporter:
  externalObjects: {}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"@
        }
        "cs" {
@"
fileFormatVersion: 2
guid: $guid
MonoImporter:
  externalObjects: {}
  serializedVersion: 2
  defaultReferences: []
  executionOrder: 0
  icon: {instanceID: 0}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"@
        }
        "asmdef" {
@"
fileFormatVersion: 2
guid: $guid
AssemblyDefinitionImporter:
  externalObjects: {}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"@
        }
        default {
@"
fileFormatVersion: 2
guid: $guid
DefaultImporter:
  externalObjects: {}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"@
        }
    }
    Set-Content -Path $metaPath -Value $content -NoNewline -Encoding UTF8
    Write-Host "  + $metaPath"
}

# Папки
Get-ChildItem -Path $root -Recurse -Directory |
    Where-Object { $_.Name -notmatch '^\.' } |
    ForEach-Object { Write-Meta $_.FullName "folder" }

# Файлы
Get-ChildItem -Path $root -Recurse -File |
    Where-Object { $_.Extension -notin '.meta' -and $_.FullName -notmatch '\\\.git\\' } |
    ForEach-Object {
        $kind = switch ($_.Extension) {
            ".cs"     { "cs" }
            ".asmdef" { "asmdef" }
            default   { "default" }
        }
        Write-Meta $_.FullName $kind
    }

Write-Host "Done."