ALTER TABLE [Locations] ADD [Qoutient] int NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220609103556_addQoutientColumn_toLocation', N'3.1.0');

GO

