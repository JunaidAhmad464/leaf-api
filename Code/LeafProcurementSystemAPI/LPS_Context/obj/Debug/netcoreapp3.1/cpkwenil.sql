ALTER TABLE [BaleRegisterationVouchers] ADD [BankId] int NULL;

GO

CREATE INDEX [IX_BaleRegisterationVouchers_BankId] ON [BaleRegisterationVouchers] ([BankId]);

GO

ALTER TABLE [BaleRegisterationVouchers] ADD CONSTRAINT [FK_BaleRegisterationVouchers_Banks_BankId] FOREIGN KEY ([BankId]) REFERENCES [Banks] ([BankID]) ON DELETE NO ACTION;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220603122205_addColumnBankId_toVoucher', N'3.1.0');

GO

ALTER TABLE [DayOpen] ADD [BankId] int NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220603122554_addColumnBankId_toDayOpen', N'3.1.0');

GO

ALTER TABLE [BaleRegisterationVouchers] ADD [AccountId] int NULL;

GO

ALTER TABLE [BaleRegisterationVouchers] ADD [BranchId] int NULL;

GO

CREATE INDEX [IX_BaleRegisterationVouchers_AccountId] ON [BaleRegisterationVouchers] ([AccountId]);

GO

CREATE INDEX [IX_BaleRegisterationVouchers_BranchId] ON [BaleRegisterationVouchers] ([BranchId]);

GO

ALTER TABLE [BaleRegisterationVouchers] ADD CONSTRAINT [FK_BaleRegisterationVouchers_BankAccounts_AccountId] FOREIGN KEY ([AccountId]) REFERENCES [BankAccounts] ([AccountID]) ON DELETE NO ACTION;

GO

ALTER TABLE [BaleRegisterationVouchers] ADD CONSTRAINT [FK_BaleRegisterationVouchers_BankBranches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [BankBranches] ([BranchID]) ON DELETE NO ACTION;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220606061459_addAccountId_BranchId_toVoucherAndDayOpen', N'3.1.0');

GO

ALTER TABLE [DayOpen] ADD [AccountId] int NULL;

GO

ALTER TABLE [DayOpen] ADD [BranchId] int NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220606062142_addBranchIdAccountId_toDayOpen', N'3.1.0');

GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'VehicleType');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [VehicleType] nvarchar(100) NOT NULL;

GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'TruckNumber');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [TruckNumber] nvarchar(20) NOT NULL;

GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'ReceiverMobile');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [ReceiverMobile] nvarchar(20) NULL;

GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'FreightTobePaid');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [FreightTobePaid] decimal(18,2) NOT NULL;

GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'DriverName');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [DriverName] nvarchar(200) NOT NULL;

GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'DriverMobile');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [DriverMobile] nvarchar(20) NOT NULL;

GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'DriverCnic');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [DriverCnic] nvarchar(15) NOT NULL;

GO

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'CarrierContractor');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [CarrierContractor] nvarchar(200) NOT NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220606113920_updateGTNtable', N'3.1.0');

GO

