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
IF SCHEMA_ID(N'Bank') IS NULL EXEC(N'CREATE SCHEMA [Bank];');

CREATE TABLE [Bank].[Branches] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [Address] nvarchar(50) NOT NULL,
    [PhoneNumber] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_Branch] PRIMARY KEY ([Id])
);

CREATE TABLE [Bank].[Managers] (
    [Id] uniqueidentifier NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(150) NOT NULL,
    [PhoneNumber] nvarchar(50) NOT NULL,
    [HireDate] datetime NOT NULL DEFAULT (GETDATE()),
    [BranchId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Manager] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Managers_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Bank].[Branches] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_Managers_BranchId] ON [Bank].[Managers] ([BranchId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260419215749_Initial_migration_branch_manager_tables', N'11.0.0-preview.3.26207.106');

COMMIT;
GO

