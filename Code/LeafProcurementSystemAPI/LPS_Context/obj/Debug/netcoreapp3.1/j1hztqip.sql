ALTER TABLE [Locations] ADD [Frieght] decimal(18,2) NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220620104726_addFrieght_toLocationTable', N'3.1.0');

GO

