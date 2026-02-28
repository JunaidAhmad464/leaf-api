ALTER TABLE [BaleRegisterationVouchers] ADD [StationaryNo] nvarchar(max) NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220601071956_addStationaryNoToVoucherTable', N'3.1.0');

GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'VehicleType');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [VehicleType] nvarchar(100) NULL;

GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'TruckNumber');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [TruckNumber] nvarchar(20) NULL;

GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'FreightTobePaid');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [FreightTobePaid] decimal(18,2) NULL;

GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'DriverName');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [DriverName] nvarchar(200) NULL;

GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'DriverMobile');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [DriverMobile] nvarchar(13) NULL;

GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'DriverCnic');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [DriverCnic] nvarchar(15) NULL;

GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GTNs]') AND [c].[name] = N'CarrierContractor');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [GTNs] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [GTNs] ALTER COLUMN [CarrierContractor] nvarchar(200) NULL;

GO

ALTER TABLE [GTNs] ADD [DriverId] int NULL;

GO

CREATE TABLE [Drivers] (
    [DriverId] int NOT NULL IDENTITY,
    [Name] nvarchar(200) NOT NULL,
    [CNIC] nvarchar(15) NOT NULL,
    [Mobile] nvarchar(13) NOT NULL,
    [VehicleType] nvarchar(100) NOT NULL,
    [CarrierContractor] nvarchar(200) NOT NULL,
    [FreightTobePaid] decimal(18,2) NOT NULL,
    [TruckNumber] nvarchar(20) NOT NULL,
    [CreatedBy] int NOT NULL,
    [UpdatedBy] int NULL,
    [CreatedOn] datetime2 NOT NULL,
    [UpdatedOn] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Drivers] PRIMARY KEY ([DriverId])
);

GO

CREATE INDEX [IX_GTNs_DriverId] ON [GTNs] ([DriverId]);

GO

ALTER TABLE [GTNs] ADD CONSTRAINT [FK_GTNs_Drivers_DriverId] FOREIGN KEY ([DriverId]) REFERENCES [Drivers] ([DriverId]) ON DELETE NO ACTION;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220602055045_addTableDriver', N'3.1.0');

GO

ALTER TABLE [Drivers] ADD [DriverCode] nvarchar(15) NOT NULL DEFAULT N'';

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220602060653_addDriverCodeToDriverTable', N'3.1.0');

GO

ALTER TABLE [Drivers] ADD [LocationId] int NOT NULL DEFAULT 0;

GO

CREATE INDEX [IX_Drivers_LocationId] ON [Drivers] ([LocationId]);

GO

ALTER TABLE [Drivers] ADD CONSTRAINT [FK_Drivers_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [Locations] ([LocationId]) ON DELETE NO ACTION;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220602072737_addLocationIdToDriverTable', N'3.1.0');

GO

ALTER TABLE [Drivers] ADD [IsSync] bit NOT NULL DEFAULT CAST(0 AS bit);

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220602073804_addIsSyncToDriverTable', N'3.1.0');

GO

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Growers]') AND [c].[name] = N'GrowerCode');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Growers] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [Growers] ALTER COLUMN [GrowerCode] nvarchar(50) NOT NULL;

GO

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Drivers]') AND [c].[name] = N'DriverCode');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Drivers] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [Drivers] ALTER COLUMN [DriverCode] nvarchar(50) NOT NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220602115024_increaseStringLength', N'3.1.0');

GO

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Drivers]') AND [c].[name] = N'Mobile');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Drivers] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [Drivers] ALTER COLUMN [Mobile] nvarchar(20) NOT NULL;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20220602115705_changeInDriver', N'3.1.0');

GO

