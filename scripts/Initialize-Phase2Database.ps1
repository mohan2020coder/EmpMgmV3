[CmdletBinding()]
param(
    [string]$PostgresUser = "postgres",
    [string]$DatabaseName = "employee_management_db",
    [string]$ApplicationUser = "emp_app",
    [string]$PsqlPath = "C:\Program Files\PostgreSQL\14\bin\psql.exe",
    [switch]$SkipMigration
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$psqlExists = Test-Path -LiteralPath $PsqlPath

if (-not $psqlExists) {
    throw "psql was not found at '$PsqlPath'. Pass -PsqlPath with the correct executable."
}

$securePassword = Read-Host "Enter the PostgreSQL password for '$PostgresUser'" -AsSecureString
$passwordPointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
$superuserPassword = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($passwordPointer)

function Invoke-Psql {
    param(
        [Parameter(Mandatory = $true)]
        [string[]]$Arguments
    )

    & $PsqlPath @Arguments

    if ($LASTEXITCODE -ne 0) {
        throw "psql failed with exit code $LASTEXITCODE."
    }
}

try {
    $passwordBytes = New-Object byte[] 24
    $randomNumberGenerator = [Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $randomNumberGenerator.GetBytes($passwordBytes)
    }
    finally {
        $randomNumberGenerator.Dispose()
    }

    $applicationPassword = [Convert]::ToBase64String($passwordBytes).TrimEnd("=")

    $env:PGPASSWORD = $superuserPassword

    $roleExists = (& $PsqlPath -h localhost -U $PostgresUser -d postgres -tAc "SELECT 1 FROM pg_roles WHERE rolname = '$ApplicationUser';" | Out-String).Trim()
    if ($LASTEXITCODE -ne 0) {
        throw "Could not query PostgreSQL roles."
    }

    if ($roleExists -eq "1") {
        Invoke-Psql -Arguments @(
            "-h", "localhost",
            "-U", $PostgresUser,
            "-d", "postgres",
            "-v", "ON_ERROR_STOP=1",
            "-c", "ALTER ROLE $ApplicationUser WITH LOGIN PASSWORD '$applicationPassword';"
        )
        Write-Host "Updated the password for role '$ApplicationUser'."
    }
    else {
        Invoke-Psql -Arguments @(
            "-h", "localhost",
            "-U", $PostgresUser,
            "-d", "postgres",
            "-v", "ON_ERROR_STOP=1",
            "-c", "CREATE ROLE $ApplicationUser WITH LOGIN PASSWORD '$applicationPassword';"
        )
        Write-Host "Created role '$ApplicationUser'."
    }

    $databaseExists = (& $PsqlPath -h localhost -U $PostgresUser -d postgres -tAc "SELECT 1 FROM pg_database WHERE datname = '$DatabaseName';" | Out-String).Trim()
    if ($LASTEXITCODE -ne 0) {
        throw "Could not query PostgreSQL databases."
    }

    if ($databaseExists -eq "1") {
        Write-Host "Database '$DatabaseName' already exists; it was not dropped or recreated."
    }
    else {
        Invoke-Psql -Arguments @(
            "-h", "localhost",
            "-U", $PostgresUser,
            "-d", "postgres",
            "-v", "ON_ERROR_STOP=1",
            "-c", "CREATE DATABASE $DatabaseName OWNER $ApplicationUser;"
        )
        Write-Host "Created database '$DatabaseName'."
    }

    $connectionString = "Host=localhost;Port=5432;Database=$DatabaseName;Username=$ApplicationUser;Password=$applicationPassword"

    Push-Location $repoRoot
    try {
        & dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connectionString --project EmployeeManagement.Web
        if ($LASTEXITCODE -ne 0) {
            throw "Could not store the connection string in user secrets."
        }

        if (-not $SkipMigration) {
            & dotnet ef database update --project EmployeeManagement.Infrastructure --startup-project EmployeeManagement.Web
            if ($LASTEXITCODE -ne 0) {
                throw "The EF Core migration did not apply successfully."
            }
        }

        $env:PGPASSWORD = $applicationPassword

        $identity = (& $PsqlPath -h localhost -U $ApplicationUser -d $DatabaseName -tAc "SELECT current_user || '@' || current_database();" | Out-String).Trim()
        if ($LASTEXITCODE -ne 0) {
            throw "The application role could not connect to '$DatabaseName'."
        }

        Write-Host "Verified application connection: $identity"

        $tables = (& $PsqlPath -h localhost -U $ApplicationUser -d $DatabaseName -tAc "SELECT table_name FROM information_schema.tables WHERE table_schema = 'public' ORDER BY table_name;" | Out-String).Trim()
        if ($LASTEXITCODE -ne 0) {
            throw "Could not list the application tables."
        }

        Write-Host "Tables:"
        Write-Host $tables
    }
    finally {
        Pop-Location
    }
}
finally {
    if ($passwordPointer -ne [IntPtr]::Zero) {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($passwordPointer)
    }

    Remove-Item Env:PGPASSWORD -ErrorAction SilentlyContinue
}
