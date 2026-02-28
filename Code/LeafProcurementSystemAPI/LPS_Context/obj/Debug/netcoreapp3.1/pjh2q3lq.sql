ALTER TABLE [BaleRegisterationVouchers] ADD [Freight] decimal(18,2) NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20230720120757_baleRegistrationVoucher_AddFreight', N'3.1.0');

GO

