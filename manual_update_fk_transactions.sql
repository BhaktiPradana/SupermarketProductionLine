IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE TABLE [Components] (
        [ComponentID] int NOT NULL IDENTITY,
        [ComponentName] nvarchar(255) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Components] PRIMARY KEY ([ComponentID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE TABLE [Projects] (
        [ProjectID] int NOT NULL IDENTITY,
        [ProjectModel] nvarchar(100) NOT NULL,
        [Description] nvarchar(255) NOT NULL,
        CONSTRAINT [PK_Projects] PRIMARY KEY ([ProjectID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE TABLE [Racks] (
        [RackID] int NOT NULL IDENTITY,
        [RackNumber] nvarchar(50) NOT NULL,
        [SlotNumber] nvarchar(50) NOT NULL,
        [Line] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_Racks] PRIMARY KEY ([RackID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE TABLE [Users] (
        [UserID] int NOT NULL IDENTITY,
        [EmployeeBadgeNumber] nvarchar(50) NOT NULL,
        [FullName] nvarchar(255) NOT NULL,
        [PasswordHash] nvarchar(255) NOT NULL,
        [IsAdmin] bit NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([UserID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE TABLE [ComponentMPNs] (
        [MPNID] int NOT NULL IDENTITY,
        [ComponentID] int NOT NULL,
        [ManufacturerCode] nvarchar(100) NOT NULL,
        [Supplier] nvarchar(max) NOT NULL,
        [MPN] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_ComponentMPNs] PRIMARY KEY ([MPNID]),
        CONSTRAINT [FK_ComponentMPNs_Components_ComponentID] FOREIGN KEY ([ComponentID]) REFERENCES [Components] ([ComponentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE TABLE [ProjectComponent] (
        [ProjectComponentID] int NOT NULL IDENTITY,
        [ProjectID] int NOT NULL,
        [ComponentID] int NOT NULL,
        [MinimumQty] int NOT NULL,
        CONSTRAINT [PK_ProjectComponent] PRIMARY KEY ([ProjectComponentID]),
        CONSTRAINT [FK_ProjectComponent_Components_ComponentID] FOREIGN KEY ([ComponentID]) REFERENCES [Components] ([ComponentID]) ON DELETE CASCADE,
        CONSTRAINT [FK_ProjectComponent_Projects_ProjectID] FOREIGN KEY ([ProjectID]) REFERENCES [Projects] ([ProjectID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE TABLE [ComponentMPNLocation] (
        [ComponentMPNLocationID] int NOT NULL IDENTITY,
        [MPNID] int NOT NULL,
        [RackID] int NOT NULL,
        [Quantity] int NOT NULL,
        CONSTRAINT [PK_ComponentMPNLocation] PRIMARY KEY ([ComponentMPNLocationID]),
        CONSTRAINT [FK_ComponentMPNLocation_ComponentMPNs_MPNID] FOREIGN KEY ([MPNID]) REFERENCES [ComponentMPNs] ([MPNID]) ON DELETE CASCADE,
        CONSTRAINT [FK_ComponentMPNLocation_Racks_RackID] FOREIGN KEY ([RackID]) REFERENCES [Racks] ([RackID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE TABLE [Transactions] (
        [TransactionID] int NOT NULL IDENTITY,
        [MPNID] int NOT NULL,
        [RackID] int NOT NULL,
        [TransactionType] nvarchar(10) NOT NULL,
        [Quantity] int NOT NULL,
        [ProjectID] int NULL,
        [UserID] int NOT NULL,
        [TransactionDate] datetime2 NOT NULL,
        [ComponentID] int NULL,
        CONSTRAINT [PK_Transactions] PRIMARY KEY ([TransactionID]),
        CONSTRAINT [FK_Transactions_ComponentMPNs_MPNID] FOREIGN KEY ([MPNID]) REFERENCES [ComponentMPNs] ([MPNID]) ON DELETE CASCADE,
        CONSTRAINT [FK_Transactions_Components_ComponentID] FOREIGN KEY ([ComponentID]) REFERENCES [Components] ([ComponentID]),
        CONSTRAINT [FK_Transactions_Projects_ProjectID] FOREIGN KEY ([ProjectID]) REFERENCES [Projects] ([ProjectID]),
        CONSTRAINT [FK_Transactions_Racks_RackID] FOREIGN KEY ([RackID]) REFERENCES [Racks] ([RackID]) ON DELETE CASCADE,
        CONSTRAINT [FK_Transactions_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([UserID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ComponentMPNLocation_MPNID_RackID] ON [ComponentMPNLocation] ([MPNID], [RackID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE INDEX [IX_ComponentMPNLocation_RackID] ON [ComponentMPNLocation] ([RackID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ComponentMPNs_ComponentID_ManufacturerCode] ON [ComponentMPNs] ([ComponentID], [ManufacturerCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE INDEX [IX_ProjectComponent_ComponentID] ON [ProjectComponent] ([ComponentID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ProjectComponent_ProjectID_ComponentID] ON [ProjectComponent] ([ProjectID], [ComponentID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE INDEX [IX_Transactions_ComponentID] ON [Transactions] ([ComponentID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE INDEX [IX_Transactions_MPNID] ON [Transactions] ([MPNID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE INDEX [IX_Transactions_ProjectID] ON [Transactions] ([ProjectID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE INDEX [IX_Transactions_RackID] ON [Transactions] ([RackID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE INDEX [IX_Transactions_UserID] ON [Transactions] ([UserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_EmployeeBadgeNumber] ON [Users] ([EmployeeBadgeNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251202080140_FixSchemaRelations'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251202080140_FixSchemaRelations', N'9.0.11');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251203015818_CleanUpComponentTransactionFK'
)
BEGIN
    ALTER TABLE [Transactions] DROP CONSTRAINT [FK_Transactions_Components_ComponentID];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251203015818_CleanUpComponentTransactionFK'
)
BEGIN
    DROP INDEX [IX_Transactions_ComponentID] ON [Transactions];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251203015818_CleanUpComponentTransactionFK'
)
BEGIN
    DECLARE @var sysname;
    SELECT @var = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Transactions]') AND [c].[name] = N'ComponentID');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [Transactions] DROP CONSTRAINT [' + @var + '];');
    ALTER TABLE [Transactions] DROP COLUMN [ComponentID];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251203015818_CleanUpComponentTransactionFK'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251203015818_CleanUpComponentTransactionFK', N'9.0.11');
END;

COMMIT;
GO
