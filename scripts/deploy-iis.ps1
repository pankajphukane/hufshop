param(
    [string]$SiteName = "HufShop",
    [string]$AppPoolName = "HufShop",
    [string]$PublishPath = "E:\Study\HufShop\publish",
    [int]$Port = 5058,
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

function Write-Step {
    param([string]$Message)
    Write-Host "`n==> $Message" -ForegroundColor Cyan
}

function Invoke-Dotnet {
    param([string[]]$DotnetArgs)
    & dotnet @DotnetArgs
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet command failed: dotnet $($DotnetArgs -join ' ')"
    }
}

$principal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    throw "Run this script in an elevated PowerShell window (Run as Administrator)."
}

$projectRoot = Split-Path -Parent $PSScriptRoot
$projectFile = Join-Path $projectRoot "HufShop.csproj"

if (-not (Test-Path $projectFile)) {
    throw "Project file not found at: $projectFile"
}

Write-Step "Stopping existing IIS site/app pool"
Import-Module WebAdministration
if (Test-Path "IIS:\Sites\$SiteName") {
    $site = Get-Website -Name $SiteName
    if ($site.State -ne "Stopped") {
        Stop-Website -Name $SiteName
    }
}
if (Test-Path "IIS:\AppPools\$AppPoolName") {
    $poolState = (Get-WebAppPoolState -Name $AppPoolName).Value
    if ($poolState -ne "Stopped") {
        Stop-WebAppPool -Name $AppPoolName
    }
}

Write-Step "Preparing publish directory"
if (-not (Test-Path $PublishPath)) {
    New-Item -Path $PublishPath -ItemType Directory | Out-Null
}
else {
    Get-ChildItem -Path $PublishPath -Force |
        Remove-Item -Recurse -Force
}

Write-Step "Publishing application"
Invoke-Dotnet -DotnetArgs @("publish", $projectFile, "-c", $Configuration, "-o", $PublishPath)

Write-Step "Ensuring log folder and permissions"
$logsPath = Join-Path $PublishPath "logs"
if (-not (Test-Path $logsPath)) {
    New-Item -Path $logsPath -ItemType Directory | Out-Null
}

icacls $PublishPath /grant "IIS_IUSRS:(OI)(CI)RX" /T | Out-Null
$appPoolIdentity = "IIS AppPool\{0}" -f $AppPoolName
icacls $logsPath /grant ("{0}:(OI)(CI)M" -f $appPoolIdentity) /T | Out-Null

Write-Step "Configuring app pool"
if (-not (Test-Path "IIS:\AppPools\$AppPoolName")) {
    New-WebAppPool -Name $AppPoolName | Out-Null
}
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name managedRuntimeVersion -Value ""
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name processModel.identityType -Value ApplicationPoolIdentity

Write-Step "Configuring site binding"
if (Test-Path "IIS:\Sites\$SiteName") {
    Stop-Website -Name $SiteName -ErrorAction SilentlyContinue
    Remove-Website -Name $SiteName
}
New-Website -Name $SiteName -Port $Port -PhysicalPath $PublishPath -ApplicationPool $AppPoolName | Out-Null

Write-Step "Starting IIS site/app pool"
Start-WebAppPool -Name $AppPoolName
Start-Website -Name $SiteName

Write-Step "Deployment complete"
Write-Host "Site: $SiteName"
Write-Host "App Pool: $AppPoolName"
Write-Host "Publish Path: $PublishPath"
Write-Host "URL: http://localhost:$Port/"
