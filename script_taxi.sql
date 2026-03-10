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
IF SCHEMA_ID(N'taxi_data') IS NULL EXEC(N'CREATE SCHEMA [taxi_data];');

CREATE TABLE [taxi_data].[SourceFile] (
    [Id] int NOT NULL IDENTITY,
    [Path] nvarchar(2048) NOT NULL,
    CONSTRAINT [PK_SourceFile] PRIMARY KEY ([Id])
);

CREATE TABLE [taxi_data].[TaxiRide] (
    [Id] int NOT NULL IDENTITY,
    [SourceNameId] int NOT NULL,
    [Pickup] datetime2 NOT NULL,
    [DropOff] datetime2 NOT NULL,
    [TravelingTime] int NOT NULL,
    [PassengerCount] int NOT NULL,
    [TripDistance] decimal(18,2) NOT NULL,
    [StoreAndFwdFlag] nvarchar(3) NOT NULL,
    [PuLocationId] int NOT NULL,
    [DoLocationId] int NOT NULL,
    [FareAmount] decimal(18,2) NOT NULL,
    [TipAmount] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_TaxiRide] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TaxiRide_SourceFile_SourceNameId] FOREIGN KEY ([SourceNameId]) REFERENCES [taxi_data].[SourceFile] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_SourceFile_Path] ON [taxi_data].[SourceFile] ([Path]);

CREATE INDEX [IX_TaxiRide_SourceNameId] ON [taxi_data].[TaxiRide] ([SourceNameId]);

CREATE INDEX [IX_TaxiRide_TipAmount] ON [taxi_data].[TaxiRide] ([TipAmount]) INCLUDE ([PuLocationId]);

CREATE INDEX [IX_TaxiRide_TravelingTime] ON [taxi_data].[TaxiRide] ([TravelingTime]);

CREATE INDEX [IX_TaxiRide_TripDistance] ON [taxi_data].[TaxiRide] ([TripDistance]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260310174617_Initial', N'10.0.3');

COMMIT;
GO

