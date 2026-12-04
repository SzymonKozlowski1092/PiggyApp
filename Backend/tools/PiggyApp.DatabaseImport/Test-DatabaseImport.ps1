param([string] $Server = '(localdb)\MSSQLLocalDB')

$ErrorActionPreference = 'Stop'
$backend = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$suffix = [Guid]::NewGuid().ToString('N')
$modules = @(
    @{ Name = 'Identity'; Schema = 'identity'; Setting = 'LEGACY_IDENTITY_CONNECTION_STRING' }
    @{ Name = 'UserProfile'; Schema = 'user_profile'; Setting = 'LEGACY_USER_PROFILE_CONNECTION_STRING' }
    @{ Name = 'Threads'; Schema = 'threads'; Setting = 'LEGACY_THREADS_CONNECTION_STRING' }
    @{ Name = 'Expenses'; Schema = 'expenses'; Setting = 'LEGACY_EXPENSES_CONNECTION_STRING' }
)
$target = "PiggyAppImportTest_${suffix}_Target"
$targetSetting = 'ConnectionStrings__PiggyApp'
$importProject = Join-Path $PSScriptRoot 'PiggyApp.DatabaseImport.csproj'
$hostProject = Join-Path $backend 'src/PiggyApp.Backend/PiggyApp.Backend.csproj'
$created = [System.Collections.Generic.List[string]]::new()
$temporarySql = Join-Path ([System.IO.Path]::GetTempPath()) "PiggyAppImportTest_$suffix.sql"
$previousEnvironment = @{}
foreach ($key in @($targetSetting) + $modules.Setting) {
    $previousEnvironment[$key] = [Environment]::GetEnvironmentVariable($key)
}

function Invoke-TestSql([string] $Database, [string[]] $Arguments) {
    & sqlcmd -S $Server -d $Database -E -C -I -b -f 65001 @Arguments
    if ($LASTEXITCODE -ne 0) { throw "sqlcmd failed for $Database." }
}

function Set-TestDatabase([string] $Setting, [string] $Database) {
    [Environment]::SetEnvironmentVariable(
        $Setting, "Server=$Server;Database=$Database;Integrated Security=True;TrustServerCertificate=True")
}

function Start-Import([int] $ExpectedExitCode) {
    & dotnet run --project $importProject --no-build
    if ($LASTEXITCODE -ne $ExpectedExitCode) { throw "Expected import exit code $ExpectedExitCode, got $LASTEXITCODE." }
}

function New-MigratedTarget([string] $Database) {
    Invoke-TestSql 'master' @('-Q', "CREATE DATABASE [$Database]")
    $created.Add($Database)
    Set-TestDatabase $targetSetting $Database
    & dotnet run --project $hostProject --no-build --no-launch-profile -- --migrate
    if ($LASTEXITCODE -ne 0) { throw 'Target migrations failed.' }
}

try {
    & dotnet build (Join-Path $backend 'PiggyApp.Backend.slnx') -m:1 --disable-build-servers -v:q
    if ($LASTEXITCODE -ne 0) { throw 'Backend build failed.' }

    foreach ($module in $modules) {
        $module.Database = "PiggyAppImportTest_${suffix}_$($module.Name)"
        Invoke-TestSql 'master' @('-Q', "CREATE DATABASE [$($module.Database)]")
        $created.Add($module.Database)
        Set-TestDatabase $module.Setting $module.Database

        # Generate the same baseline tables in dbo as the legacy service projects did.
        $project = Join-Path $backend "src/$($module.Name)Service/PiggyApp.$($module.Name).Infrastructure/PiggyApp.$($module.Name).Infrastructure.csproj"
        $migrationRange = @()
        if ($module.Name -eq 'Identity') { $migrationRange = @('0', '20260928150651_Init') }
        & dotnet ef migrations script @migrationRange --project $project --no-build --output $temporarySql
        if ($LASTEXITCODE -ne 0) { throw "Could not generate the $($module.Name) fixture." }
        $script = Get-Content -Raw -LiteralPath $temporarySql
        $script = $script.Replace("[$($module.Schema)]", '[dbo]').Replace("N'$($module.Schema)'", "N'dbo'")
        Set-Content -LiteralPath $temporarySql -Value $script -Encoding utf8 -NoNewline
        Invoke-TestSql $module.Database @('-i', $temporarySql)
    }

    $id = '11111111-1111-1111-1111-111111111111'
    $member = '22222222-2222-2222-2222-222222222222'
    Invoke-TestSql $modules[0].Database @('-Q', @"
        INSERT dbo.Users (Id, Email, PasswordHash, Status, FailedLoginAttempts, CreatedAt, UpdatedAt)
        VALUES ('$id', 'test@example.test', 'fixture-hash', 'Active', 0, SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET());
        INSERT dbo.Sessions (Id, UserId, RefreshTokenHash, DeviceId, CreatedAt, ExpiresAt)
        VALUES ('$id', '$id', 'fixture-refresh', '$id', SYSDATETIMEOFFSET(), DATEADD(day, 1, SYSDATETIMEOFFSET()));
        UPDATE dbo.VerificationCodeTypes SET MaxAttempts = 8 WHERE Id = 1;
        DBCC CHECKIDENT ('dbo.VerificationCodeTypes', RESEED, 97) WITH NO_INFOMSGS;
"@)
    Invoke-TestSql $modules[1].Database @('-Q', @"
        INSERT dbo.Profiles (UserId, Username) VALUES ('$id', 'Test profile');
        INSERT dbo.UserPreferences (UserId, CurrencyId, LanguageId) VALUES ('$id', 1, 1);
"@)
    Invoke-TestSql $modules[2].Database @('-Q', @"
        INSERT dbo.Threads (Id, CurrencyCode, ThreadTypeId, CreatedAt, UpdatedAt)
        VALUES ('$id', 'PLN', 1, SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET());
        INSERT dbo.ThreadMembers (Id, DisplayName, JoinedAt, ProfileId, RoleId, ThreadId)
        VALUES ('$member', 'Test member', SYSDATETIMEOFFSET(), '$id', 1, '$id');
"@)
    Invoke-TestSql $modules[3].Database @('-Q', @"
        DECLARE @now datetimeoffset = SYSDATETIMEOFFSET();
        INSERT dbo.Expenses (Id, Name, OriginalCurrencyCode, ThreadCurrencyCode, OriginalCurrencyPrecision,
            ThreadCurrencyPrecision, FxRateOriginalToThread, TotalOriginalCurrency, TotalThreadCurrency,
            ExpenseDate, CreatedAt, UpdatedAt, CreatedByThreadMemberId, ThreadId)
        VALUES ('$id', 'Dinner', 'PLN', 'PLN', 2, 2, 1, 12.50, 12.50, @now, @now, @now, '$member', '$id');
        INSERT dbo.ExpensePayers VALUES ('$id', '$member', 12.50, 12.50);
        ALTER TABLE dbo.ExpensePayers ADD IncompatibleColumn int NULL;
"@)

    New-MigratedTarget $target

    Start-Import 1
    Invoke-TestSql $target @('-Q', @"
        IF EXISTS (SELECT 1 FROM [identity].Users) OR EXISTS (SELECT 1 FROM user_profile.Profiles)
            OR EXISTS (SELECT 1 FROM threads.Threads) OR EXISTS (SELECT 1 FROM expenses.Expenses)
            OR (SELECT MaxAttempts FROM [identity].VerificationCodeTypes WHERE Id = 1) <> 3
            THROW 50000, 'The failed import left target data behind.', 1;
"@)

    Invoke-TestSql $modules[3].Database @('-Q', 'ALTER TABLE dbo.ExpensePayers DROP COLUMN IncompatibleColumn')
    Start-Import 0
    Start-Import 1
    Invoke-TestSql $target @('-Q', @"
        IF NOT EXISTS (
            SELECT 1 FROM [identity].Users AS u
            JOIN [identity].Sessions AS s ON s.UserId = u.Id
            JOIN user_profile.Profiles AS p ON p.UserId = u.Id
            JOIN user_profile.UserPreferences AS up ON up.UserId = p.UserId
            JOIN threads.ThreadMembers AS m ON m.ProfileId = p.UserId
            JOIN threads.Threads AS t ON t.Id = m.ThreadId
            JOIN expenses.Expenses AS e ON e.ThreadId = t.Id AND e.CreatedByThreadMemberId = m.Id
            JOIN expenses.ExpensePayers AS ep ON ep.ExpenseId = e.Id AND ep.ThreadMemberId = m.Id
            WHERE u.Id = '$id' AND t.Id = '$id' AND e.Id = '$id' AND s.Id = '$id' AND m.Id = '$member'
                AND s.RefreshTokenHash = 'fixture-refresh' AND ep.AmountPaidThreadCurrency = 12.50
                AND up.LanguageId = 1 AND up.CurrencyId = 1
        ) THROW 50000, 'Imported keys or values do not match.', 1;
        IF (SELECT MaxAttempts FROM [identity].VerificationCodeTypes WHERE Id = 1) <> 8
            THROW 50000, 'Legacy reference data was not preserved.', 1;
        IF NOT EXISTS (SELECT 1 FROM [identity].VerificationCodeTypes WHERE Id = 2 AND Name = 'PasswordReset' AND MaxAttempts = 3)
            THROW 50000, 'The legacy import removed or changed the migrated reset code type.', 1;
        INSERT [identity].VerificationCodeTypes (Name, MaxAttempts) VALUES ('PostImport', 4);
        IF SCOPE_IDENTITY() <> 98 THROW 50000, 'The identity sequence was not preserved.', 1;
"@)

    $versionedTarget = "${target}_WithResetType"
    New-MigratedTarget $versionedTarget
    Invoke-TestSql $modules[0].Database @('-Q', @"
        SET IDENTITY_INSERT dbo.VerificationCodeTypes ON;
        INSERT dbo.VerificationCodeTypes (Id, Name, MaxAttempts) VALUES (2, 'IncompatibleType', 5);
        SET IDENTITY_INSERT dbo.VerificationCodeTypes OFF;
"@)
    Start-Import 1
    Invoke-TestSql $modules[0].Database @('-Q', "UPDATE dbo.VerificationCodeTypes SET Name = 'PasswordReset' WHERE Id = 2;")
    Start-Import 0
    Invoke-TestSql $versionedTarget @('-Q', @"
        IF NOT EXISTS (SELECT 1 FROM [identity].VerificationCodeTypes WHERE Id = 2 AND Name = 'PasswordReset' AND MaxAttempts = 5)
            THROW 50000, 'The source reset code configuration was not imported.', 1;
"@)
    Write-Output 'SQL Server import checks passed.'
}
finally {
    foreach ($key in $previousEnvironment.Keys) {
        [Environment]::SetEnvironmentVariable($key, $previousEnvironment[$key])
    }
    if (Test-Path -LiteralPath $temporarySql) { Remove-Item -LiteralPath $temporarySql }
    foreach ($database in $created) {
        Invoke-TestSql 'master' @('-Q', "DROP DATABASE [$database]")
    }
}
