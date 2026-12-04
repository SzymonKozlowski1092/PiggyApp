using System.Data;
using System.Data.Common;
using System.Globalization;
using Microsoft.Data.SqlClient;

return await LegacyImport.RunAsync();

internal static class LegacyImport
{
    private const string TargetSetting = "ConnectionStrings__PiggyApp";
    private const string VerificationCodeTypesTable = "VerificationCodeTypes";
    private const int PasswordResetTypeId = 2;
    private const string PasswordResetTypeName = "PasswordReset";

    // Tables are ordered so that each local FK's principal is already present.
    private static readonly Module[] Modules =
    [
        new("identity", "LEGACY_IDENTITY_CONNECTION_STRING",
            [new("Users"), new(VerificationCodeTypesTable, 2), new("Sessions"), new("VerificationCodes")]),
        new("user_profile", "LEGACY_USER_PROFILE_CONNECTION_STRING",
            [new("Currencies", 5), new("Languages", 1), new("Persons"), new("Profiles"), new("UserPreferences")]),
        new("threads", "LEGACY_THREADS_CONNECTION_STRING",
            [new("ThreadMemberRoles", 3), new("ThreadTypes", 2), new("Threads"), new("ContactThreads"),
             new("GroupThreads"), new("InviteCodes"), new("ThreadMembers")]),
        new("expenses", "LEGACY_EXPENSES_CONNECTION_STRING",
            [new("Expenses"), new("ExpensesEvents"), new("Settlements"), new("SplitMethod", 4),
             new("ExpensePayers"), new("ExpenseItems"), new("ExpenseItemAllocations")])
    ];

    public static async Task<int> RunAsync()
    {
        using var cancellation = new CancellationTokenSource();
        Console.CancelKeyPress += (_, args) =>
        {
            args.Cancel = true;
            cancellation.Cancel();
        };
        var ct = cancellation.Token;
        var phase = "configuration";
        try
        {
            var sourceSettings = Modules.ToDictionary(module => module, module => ConnectionString(module.Setting));
            await using var target = new SqlConnection(ConnectionString(TargetSetting));
            phase = "target connection";
            await target.OpenAsync(ct);
            var targetIdentity = await GetDatabaseIdentityAsync(target, ct);
            var sourceIdentities = new HashSet<DatabaseIdentity> { targetIdentity };
            await using var transaction = (SqlTransaction)await target.BeginTransactionAsync(IsolationLevel.Serializable, ct);

            phase = "target validation";
            await LockTargetAsync(target, transaction, ct);
            await EnsureEmptyTargetAsync(target, transaction, ct);

            foreach (var module in Modules)
            {
                phase = $"source connection for {module.Schema}";
                await using var source = new SqlConnection(sourceSettings[module]);
                await source.OpenAsync(ct);
                if (!sourceIdentities.Add(await GetDatabaseIdentityAsync(source, ct)))
                    throw new ImportException($"The server and database for {module.Setting} must be unique.");

                foreach (var table in module.Tables)
                {
                    phase = $"copy of [{module.Schema}].[{table.Name}]";
                    var count = await CopyTableAsync(source, target, transaction, module.Schema, table, ct);
                    Console.WriteLine($"{module.Schema}.{table.Name}: {count} rows staged");
                }
            }

            phase = "commit";
            // Once the copy and validation are complete, let the commit finish even if Ctrl+C is pressed.
            ct.ThrowIfCancellationRequested();
            await transaction.CommitAsync(CancellationToken.None);
            Console.WriteLine("Import committed.");
            return 0;
        }
        catch (ImportException exception)
        {
            Console.Error.WriteLine(exception.Message);
        }
        catch (OperationCanceledException)
        {
            Console.Error.WriteLine("Import canceled.");
        }
        catch (SqlException exception)
        {
            // SQL messages can contain duplicate key values and other user data.
            Console.Error.WriteLine($"SQL Server error {exception.Number} during {phase}.");
        }
        catch (InvalidOperationException)
        {
            Console.Error.WriteLine($"Import could not complete during {phase}.");
        }

        return 1;
    }

    private static string ConnectionString(string setting)
    {
        var value = Environment.GetEnvironmentVariable(setting);
        if (string.IsNullOrWhiteSpace(value))
            throw new ImportException($"Set {setting} to a SQL Server connection string.");

        SqlConnectionStringBuilder parsed;
        try
        {
            parsed = new SqlConnectionStringBuilder(value);
        }
        catch (ArgumentException)
        {
            throw new ImportException($"{setting} is not a valid SQL Server connection string.");
        }

        if (string.IsNullOrWhiteSpace(parsed.DataSource) || string.IsNullOrWhiteSpace(parsed.InitialCatalog))
            throw new ImportException($"{setting} must specify both a server and a database.");
        return parsed.ConnectionString;
    }

    private static async Task<DatabaseIdentity> GetDatabaseIdentityAsync(SqlConnection connection, CancellationToken ct)
    {
        using var command = new SqlCommand("SELECT CONVERT(nvarchar(128), SERVERPROPERTY('ServerName')), DB_NAME()", connection);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, ct);
        if (!await reader.ReadAsync(ct) || await reader.IsDBNullAsync(0, ct))
            throw new ImportException("The database server could not identify itself.");
        return new DatabaseIdentity(reader.GetString(0).ToUpperInvariant(), reader.GetString(1).ToUpperInvariant());
    }

    private static async Task LockTargetAsync(SqlConnection target, SqlTransaction transaction, CancellationToken ct)
    {
        using var command = new SqlCommand("""
            DECLARE @result int;
            EXEC @result = sys.sp_getapplock @Resource = N'PiggyAppLegacyImport', @LockMode = N'Exclusive',
                @LockOwner = N'Transaction', @LockTimeout = 0;
            SELECT @result;
            """, target, transaction);
        if ((int)(await command.ExecuteScalarAsync(ct))! < 0)
            throw new ImportException("Another import already holds the target database lock.");
    }

    private static async Task EnsureEmptyTargetAsync(SqlConnection target, SqlTransaction transaction, CancellationToken ct)
    {
        foreach (var module in Modules)
        {
            foreach (var table in module.Tables)
            {
                var name = $"[{module.Schema}].[{table.Name}]";
                if (await CountRowsAsync(target, name, transaction, ct) != table.SeedRows)
                    throw new ImportException($"Target {name} has unexpected rows. Use a newly migrated target database.");

                if (table.Name == VerificationCodeTypesTable &&
                    !await HasPasswordResetTypeAsync(target, name, transaction, ct))
                    throw new ImportException($"Target {name} is missing the password reset code type. Apply the latest migrations.");
            }
        }
    }

    private static async Task<long> CopyTableAsync(
        SqlConnection source, SqlConnection target, SqlTransaction transaction, string schema, Table table, CancellationToken ct)
    {
        var sourceName = $"[dbo].[{table.Name}]";
        var targetName = $"[{schema}].[{table.Name}]";
        var count = await CountRowsAsync(source, sourceName, null, ct);
        var preservePasswordResetType = table.Name == VerificationCodeTypesTable &&
            !await HasPasswordResetTypeAsync(source, sourceName, null, ct);

        using var sourceCommand = new SqlCommand($"SELECT * FROM {sourceName}", source) { CommandTimeout = 0 };
        using var targetCommand = new SqlCommand($"SELECT TOP (0) * FROM {targetName}", target, transaction);
        await using var reader = await sourceCommand.ExecuteReaderAsync(CommandBehavior.SequentialAccess, ct);
        string[] columns;
        await using (var targetReader = await targetCommand.ExecuteReaderAsync(ct))
            columns = MatchColumns(reader.GetColumnSchema(), targetReader.GetColumnSchema(), targetName);

        if (table.SeedRows > 0)
        {
            using var delete = new SqlCommand($"DELETE FROM {targetName}", target, transaction);
            if (preservePasswordResetType)
            {
                delete.CommandText += " WHERE [Id] <> @passwordResetTypeId";
                delete.Parameters.Add("@passwordResetTypeId", SqlDbType.Int).Value = PasswordResetTypeId;
            }
            await delete.ExecuteNonQueryAsync(ct);
        }

        using var bulk = new SqlBulkCopy(target,
            SqlBulkCopyOptions.CheckConstraints | SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.KeepNulls, transaction)
        {
            DestinationTableName = targetName,
            EnableStreaming = true,
            BulkCopyTimeout = 0
        };
        foreach (var column in columns)
            bulk.ColumnMappings.Add(column, column);
        await bulk.WriteToServerAsync(reader, ct);
        await reader.CloseAsync();

        var expectedCount = count + (preservePasswordResetType ? 1 : 0);
        if (await CountRowsAsync(target, targetName, transaction, ct) != expectedCount)
            throw new ImportException($"Row count changed while copying {targetName}. Stop source writes and retry.");

        if (table.Name == VerificationCodeTypesTable)
            await ReseedVerificationCodeTypesAsync(source, target, transaction, ct);
        return count;
    }

    private static async Task<bool> HasPasswordResetTypeAsync(
        SqlConnection connection, string table, SqlTransaction? transaction, CancellationToken ct)
    {
        using var command = new SqlCommand($"""
            SELECT [Id], [Name] FROM {table} WHERE [Id] = @id OR [Name] = @name
            """, connection, transaction);
        command.Parameters.Add("@id", SqlDbType.Int).Value = PasswordResetTypeId;
        command.Parameters.Add("@name", SqlDbType.NVarChar, 450).Value = PasswordResetTypeName;

        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
            return false;

        if (reader.GetInt32(0) != PasswordResetTypeId ||
            !string.Equals(reader.GetString(1), PasswordResetTypeName, StringComparison.Ordinal) ||
            await reader.ReadAsync(ct))
            throw new ImportException($"{table} contains a conflicting password reset code type. Expected id {PasswordResetTypeId} and name {PasswordResetTypeName}.");

        return true;
    }

    private static string[] MatchColumns(IReadOnlyCollection<DbColumn> source, IReadOnlyCollection<DbColumn> target, string table)
    {
        var sourceColumns = source.ToDictionary(column => column.ColumnName, StringComparer.Ordinal);
        if (source.Count != target.Count || target.Any(column =>
            !sourceColumns.TryGetValue(column.ColumnName, out var counterpart) ||
            counterpart.DataTypeName != column.DataTypeName || counterpart.ColumnSize != column.ColumnSize ||
            counterpart.NumericPrecision != column.NumericPrecision || counterpart.NumericScale != column.NumericScale))
            throw new ImportException($"Source and target columns differ for {table}.");
        return target.Select(column => column.ColumnName).ToArray();
    }

    private static async Task<long> CountRowsAsync(
        SqlConnection connection, string table, SqlTransaction? transaction, CancellationToken ct)
    {
        using var command = new SqlCommand($"SELECT COUNT_BIG(*) FROM {table}", connection, transaction) { CommandTimeout = 0 };
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    private static async Task ReseedVerificationCodeTypesAsync(
        SqlConnection source, SqlConnection target, SqlTransaction transaction, CancellationToken ct)
    {
        using var current = new SqlCommand("""
            SELECT CONVERT(int, CASE WHEN IDENT_CURRENT('dbo.VerificationCodeTypes') > COALESCE(MAX(Id), 0)
                THEN IDENT_CURRENT('dbo.VerificationCodeTypes') ELSE COALESCE(MAX(Id), 0) END)
            FROM [dbo].[VerificationCodeTypes]
            """, source);
        var identity = Math.Max(PasswordResetTypeId, (int)(await current.ExecuteScalarAsync(ct))!);
        var value = identity.ToString(CultureInfo.InvariantCulture);
        using var reseed = new SqlCommand(
            $"DBCC CHECKIDENT ('identity.VerificationCodeTypes', RESEED, {value}) WITH NO_INFOMSGS", target, transaction);
        await reseed.ExecuteNonQueryAsync(ct);
    }

    private sealed record Table(string Name, long SeedRows = 0);
    private sealed record Module(string Schema, string Setting, Table[] Tables);
    private sealed record DatabaseIdentity(string Server, string Database);
    private sealed class ImportException(string message) : Exception(message);
}
