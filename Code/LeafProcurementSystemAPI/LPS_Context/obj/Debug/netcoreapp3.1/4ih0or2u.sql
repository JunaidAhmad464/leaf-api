ALTER TABLE [GTNs] ADD [BusinessDay] datetime2 NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220615052003_addBusinessDay_toGTN', N'3.1.0');

GO

