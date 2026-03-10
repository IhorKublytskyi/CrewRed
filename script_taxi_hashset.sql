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
IF SCHEMA_ID(N'taxi_data_distinct') IS NULL EXEC(N'CREATE SCHEMA [taxi_data_distinct];');

CREATE TABLE [taxi_data_distinct].[SourceNameEntities] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_SourceNameEntities] PRIMARY KEY ([Id])
);

CREATE TABLE [taxi_data_distinct].[TaxiDataEntities] (
    [Id] int NOT NULL IDENTITY,
    [SourceNameId] int NOT NULL,
    [Pickup] datetime2 NOT NULL,
    [DropOff] datetime2 NOT NULL,
    [PassengerCount] int NOT NULL,
    CONSTRAINT [PK_TaxiDataEntities] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TaxiDataEntities_SourceNameEntities_SourceNameId] FOREIGN KEY ([SourceNameId]) REFERENCES [taxi_data_distinct].[SourceNameEntities] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_SourceNameEntities_Name] ON [taxi_data_distinct].[SourceNameEntities] ([Name]);

CREATE UNIQUE INDEX [IX_TaxiDataEntities_SourceNameId_Pickup_DropOff_PassengerCount] ON [taxi_data_distinct].[TaxiDataEntities] ([SourceNameId], [Pickup], [DropOff], [PassengerCount]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260310171149_Initial', N'10.0.3');

COMMIT;
GO

