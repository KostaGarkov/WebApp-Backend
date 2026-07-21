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
CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [Username] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260703195727_Init', N'10.0.9');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'Username');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [Users] ALTER COLUMN [Username] nvarchar(450) NOT NULL;

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'Email');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [Users] ALTER COLUMN [Email] nvarchar(450) NOT NULL;

ALTER TABLE [Users] ADD [FirstNameCyr] nvarchar(100) NOT NULL DEFAULT N'';

ALTER TABLE [Users] ADD [FirstNameLat] nvarchar(100) NOT NULL DEFAULT N'';

ALTER TABLE [Users] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Users] ADD [LastNameCyr] nvarchar(100) NOT NULL DEFAULT N'';

ALTER TABLE [Users] ADD [LastNameLat] nvarchar(100) NOT NULL DEFAULT N'';

ALTER TABLE [Users] ADD [Phone] nvarchar(50) NOT NULL DEFAULT N'';

CREATE TABLE [Roles] (
    [Id] int NOT NULL IDENTITY,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);

CREATE TABLE [RoleTranslations] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] int NOT NULL,
    [Language] nvarchar(450) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_RoleTranslations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RoleTranslations_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [UserRoles] (
    [UserId] int NOT NULL,
    [RoleId] int NOT NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);

CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);

CREATE UNIQUE INDEX [IX_RoleTranslations_RoleId_Language] ON [RoleTranslations] ([RoleId], [Language]);

CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260711152405_AddRolesAndTranslations', N'10.0.9');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [PermissionElementTypes] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(50) NOT NULL,
    [NameBg] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [DescriptionBg] nvarchar(255) NULL,
    [DescriptionEn] nvarchar(255) NULL,
    CONSTRAINT [PK_PermissionElementTypes] PRIMARY KEY ([Id])
);

CREATE TABLE [PermissionStates] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(50) NOT NULL,
    [NameBg] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [DescriptionBg] nvarchar(255) NULL,
    [DescriptionEn] nvarchar(255) NULL,
    CONSTRAINT [PK_PermissionStates] PRIMARY KEY ([Id])
);

CREATE TABLE [Permissions] (
    [Id] int NOT NULL IDENTITY,
    [Key] nvarchar(200) NOT NULL,
    [ElementTypeId] int NOT NULL,
    [StateId] int NOT NULL,
    [ParentId] int NULL,
    [Order] int NOT NULL,
    [NameBg] nvarchar(200) NOT NULL,
    [NameEn] nvarchar(200) NOT NULL,
    [DescriptionBg] nvarchar(500) NULL,
    [DescriptionEn] nvarchar(500) NULL,
    CONSTRAINT [PK_Permissions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Permissions_PermissionElementTypes_ElementTypeId] FOREIGN KEY ([ElementTypeId]) REFERENCES [PermissionElementTypes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Permissions_PermissionStates_StateId] FOREIGN KEY ([StateId]) REFERENCES [PermissionStates] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Permissions_Permissions_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [Permissions] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [RolePermissions] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] int NOT NULL,
    [PermissionId] int NOT NULL,
    CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RolePermissions_Permissions_PermissionId] FOREIGN KEY ([PermissionId]) REFERENCES [Permissions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RolePermissions_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Permissions_ElementTypeId] ON [Permissions] ([ElementTypeId]);

CREATE INDEX [IX_Permissions_ParentId] ON [Permissions] ([ParentId]);

CREATE INDEX [IX_Permissions_StateId] ON [Permissions] ([StateId]);

CREATE INDEX [IX_RolePermissions_PermissionId] ON [RolePermissions] ([PermissionId]);

CREATE INDEX [IX_RolePermissions_RoleId] ON [RolePermissions] ([RoleId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260721183623_InitialRolePermissions', N'10.0.9');

COMMIT;
GO

