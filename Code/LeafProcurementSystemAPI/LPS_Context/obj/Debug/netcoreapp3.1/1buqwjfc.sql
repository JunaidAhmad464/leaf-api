ALTER TABLE [Growers] ADD [DeActivate] bit NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220607113732_addColumnDeActivate_toGrower', N'3.1.0');

GO

