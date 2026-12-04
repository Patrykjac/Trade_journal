using TradeJournal.Core;
using TradeJournal.Core.Repositories;
using TradeJournal.Data;
using Microsoft.Data.Sqlite;

namespace TradeJournal.Tests;

// Dziedziczy cały kontrakt z AccountRepositoryContractTests,
// a tu dokłada tylko to, co dotyczy bazy w pliku.
public class SqliteAccountRepositoryTests : AccountRepositoryContractTests, IDisposable
{
    private readonly string _path =
        Path.Combine(Path.GetTempPath(), $"tradejournal-test-{Guid.NewGuid():N}.db");

    protected override IAccountRepository CreateRepository() =>
        new SqliteAccountRepository($"Data Source={_path};Pooling=False");

    [Fact]
    public void Data_SurvivesCreatingNewRepositoryOnTheSameFile()
    {
        var account = new Account("Konto A", 25000m);
        account.AddEntry(new DayEntry(new DateOnly(2025, 1, 10), 123.45m));
        Repository.Add(account);

        var reopened = CreateRepository();

        var loaded = Assert.Single(reopened.GetAll());
        Assert.Equal(account.Id, loaded.Id);
        Assert.Equal(25000m, loaded.StartingBalance);
        Assert.Equal(123.45m, Assert.Single(loaded.Entries).Pnl);
    }

    [Fact]
    public void Update_ReplacesEntriesInsteadOfDuplicatingThem()
    {
        var account = new Account("Konto A", 1000m);
        Repository.Add(account);
        account.AddEntry(new DayEntry(new DateOnly(2025, 1, 10), 100m));

        Repository.Update(account);
        Repository.Update(account);

        Assert.Single(Repository.GetById(account.Id)!.Entries);
    }

        [Fact]
    public void Constructor_MigratesDatabaseCreatedWithoutPresetColumn()
    {
        var connectionString = $"Data Source={_path};Pooling=False";
        var id = Guid.NewGuid();

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText =
                "CREATE TABLE accounts (id TEXT PRIMARY KEY, name TEXT NOT NULL, starting_balance TEXT NOT NULL); " +
                "CREATE TABLE day_entries (account_id TEXT NOT NULL, date TEXT NOT NULL, pnl TEXT NOT NULL, note TEXT NOT NULL, PRIMARY KEY (account_id, date)); " +
                $"INSERT INTO accounts (id, name, starting_balance) VALUES ('{id}', 'Stare konto', '1000');";
            command.ExecuteNonQuery();
        }

        var repository = new SqliteAccountRepository(connectionString);

        var account = Assert.Single(repository.GetAll());
        Assert.Equal("Stare konto", account.Name);
        Assert.Null(account.Preset);
    }

    public void Dispose()
    {
        if (File.Exists(_path))
            File.Delete(_path);
    }
}