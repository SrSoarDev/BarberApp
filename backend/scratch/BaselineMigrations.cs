using Microsoft.Data.SqlClient;

string connectionString = "Server=localhost;Database=BarberApp;Trusted_Connection=True;Encrypt=False;";
string initialMigration = "20260413190001_InitialCreate";
string phase2Migration = "20260413192433_Phase2_TransactionalEntities";
string productVersion = "10.0.5";

using var connection = new SqlConnection(connectionString);
connection.Open();

// Create the table if it doesn't exist
var createTableCmd = connection.CreateCommand();
createTableCmd.CommandText = @"
IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;";
createTableCmd.ExecuteNonQuery();

// Insert the migrations
void InsertMigration(string id) {
    var cmd = connection.CreateCommand();
    cmd.CommandText = "IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = @id) INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (@id, @version)";
    cmd.Parameters.AddWithValue("@id", id);
    cmd.Parameters.AddWithValue("@version", productVersion);
    cmd.ExecuteNonQuery();
}

InsertMigration(initialMigration);
InsertMigration(phase2Migration);

Console.WriteLine("Migrations baselined successfully.");
