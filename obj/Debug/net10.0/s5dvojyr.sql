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
ALTER TABLE [RoleTranslation] DROP CONSTRAINT [FK_RoleTranslation_Role_RoleId];

ALTER TABLE [UserRole] DROP CONSTRAINT [FK_UserRole_Role_RoleId];

ALTER TABLE [UserRole] DROP CONSTRAINT [FK_UserRole_Users_UserId];

ALTER TABLE [UserRole] DROP CONSTRAINT [PK_UserRole];

ALTER TABLE [RoleTranslation] DROP CONSTRAINT [PK_RoleTranslation];

ALTER TABLE [Role] DROP CONSTRAINT [PK_Role];

EXEC sp_rename N'[UserRole]', N'UserRoles', 'OBJECT';

EXEC sp_rename N'[RoleTranslation]', N'RoleTranslations', 'OBJECT';

EXEC sp_rename N'[Role]', N'Roles', 'OBJECT';

EXEC sp_rename N'[UserRoles].[IX_UserRole_RoleId]', N'IX_UserRoles_RoleId', 'INDEX';

EXEC sp_rename N'[RoleTranslations].[IX_RoleTranslation_RoleId_Language]', N'IX_RoleTranslations_RoleId_Language', 'INDEX';

ALTER TABLE [UserRoles] ADD CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]);

ALTER TABLE [RoleTranslations] ADD CONSTRAINT [PK_RoleTranslations] PRIMARY KEY ([Id]);

ALTER TABLE [Roles] ADD CONSTRAINT [PK_Roles] PRIMARY KEY ([Id]);

ALTER TABLE [RoleTranslations] ADD CONSTRAINT [FK_RoleTranslations_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE;

ALTER TABLE [UserRoles] ADD CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE;

ALTER TABLE [UserRoles] ADD CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260711144428_AddRolesAndTranslations', N'10.0.9');

COMMIT;
GO

