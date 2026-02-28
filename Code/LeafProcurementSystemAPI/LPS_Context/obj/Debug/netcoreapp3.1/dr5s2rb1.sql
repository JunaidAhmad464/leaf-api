ALTER TABLE [BaleRegisterationVouchers] ADD [TransportCharges] decimal(18,2) NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220622054053_transportCharges_toVoucherTable', N'3.1.0');

GO

