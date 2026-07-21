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
ALTER TABLE [Permission] DROP CONSTRAINT [FK_Permission_PermissionElementType_ElementTypeId];

ALTER TABLE [Permission] DROP CONSTRAINT [FK_Permission_PermissionState_StateId];

ALTER TABLE [Permission] DROP CONSTRAINT [FK_Permission_Permission_ParentId];

ALTER TABLE [RolePermission] DROP CONSTRAINT [FK_RolePermission_Permission_PermissionId];

ALTER TABLE [RolePermission] DROP CONSTRAINT [FK_RolePermission_Roles_RoleId];

ALTER TABLE [RolePermission] DROP CONSTRAINT [PK_RolePermission];

ALTER TABLE [PermissionState] DROP CONSTRAINT [PK_PermissionState];

ALTER TABLE [PermissionElementType] DROP CONSTRAINT [PK_PermissionElementType];

ALTER TABLE [Permission] DROP CONSTRAINT [PK_Permission];

EXEC sp_rename N'[RolePermission]', N'RolePermissions', 'OBJECT';

EXEC sp_rename N'[PermissionState]', N'PermissionStates', 'OBJECT';

EXEC sp_rename N'[PermissionElementType]', N'PermissionElementTypes', 'OBJECT';

EXEC sp_rename N'[Permission]', N'Permissions', 'OBJECT';

EXEC sp_rename N'[RolePermissions].[IX_RolePermission_RoleId]', N'IX_RolePermissions_RoleId', 'INDEX';

EXEC sp_rename N'[RolePermissions].[IX_RolePermission_PermissionId]', N'IX_RolePermissions_PermissionId', 'INDEX';

EXEC sp_rename N'[Permissions].[IX_Permission_StateId]', N'IX_Permissions_StateId', 'INDEX';

EXEC sp_rename N'[Permissions].[IX_Permission_ParentId]', N'IX_Permissions_ParentId', 'INDEX';

EXEC sp_rename N'[Permissions].[IX_Permission_ElementTypeId]', N'IX_Permissions_ElementTypeId', 'INDEX';

ALTER TABLE [RolePermissions] ADD CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([Id]);

ALTER TABLE [PermissionStates] ADD CONSTRAINT [PK_PermissionStates] PRIMARY KEY ([Id]);

ALTER TABLE [PermissionElementTypes] ADD CONSTRAINT [PK_PermissionElementTypes] PRIMARY KEY ([Id]);

ALTER TABLE [Permissions] ADD CONSTRAINT [PK_Permissions] PRIMARY KEY ([Id]);

ALTER TABLE [Permissions] ADD CONSTRAINT [FK_Permissions_PermissionElementTypes_ElementTypeId] FOREIGN KEY ([ElementTypeId]) REFERENCES [PermissionElementTypes] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Permissions] ADD CONSTRAINT [FK_Permissions_PermissionStates_StateId] FOREIGN KEY ([StateId]) REFERENCES [PermissionStates] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Permissions] ADD CONSTRAINT [FK_Permissions_Permissions_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [Permissions] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [RolePermissions] ADD CONSTRAINT [FK_RolePermissions_Permissions_PermissionId] FOREIGN KEY ([PermissionId]) REFERENCES [Permissions] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [RolePermissions] ADD CONSTRAINT [FK_RolePermissions_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260721182920_InitialRolePermissions', N'10.0.9');

COMMIT;
GO

