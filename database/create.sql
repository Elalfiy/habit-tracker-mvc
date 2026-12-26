CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(150) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Categories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(40) NOT NULL,
    [Color] nvarchar(7) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Habits] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(80) NOT NULL,
    [Description] nvarchar(300) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [Points] int NOT NULL,
    [IsArchived] bit NOT NULL,
    [CategoryId] int NOT NULL,
    [UserId] int NOT NULL,
    CONSTRAINT [PK_Habits] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Habits_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]),
    CONSTRAINT [FK_Habits_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [CheckIns] (
    [Id] int NOT NULL IDENTITY,
    [Date] datetime2 NOT NULL,
    [Points] int NOT NULL,
    [HabitId] int NOT NULL,
    CONSTRAINT [PK_CheckIns] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CheckIns_Habits_HabitId] FOREIGN KEY ([HabitId]) REFERENCES [Habits] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Rewards] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(80) NOT NULL,
    [Cost] int NOT NULL,
    [UserId] int NOT NULL,
    CONSTRAINT [PK_Rewards] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Rewards_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Redemptions] (
    [Id] int NOT NULL IDENTITY,
    [RewardName] nvarchar(80) NOT NULL,
    [Cost] int NOT NULL,
    [RedeemedAt] datetime2 NOT NULL,
    [UserId] int NOT NULL,
    CONSTRAINT [PK_Redemptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Redemptions_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
CREATE UNIQUE INDEX [IX_Categories_Name] ON [Categories] ([Name]);
CREATE INDEX [IX_Habits_CategoryId] ON [Habits] ([CategoryId]);
CREATE INDEX [IX_Habits_UserId] ON [Habits] ([UserId]);
CREATE UNIQUE INDEX [IX_CheckIns_HabitId_Date] ON [CheckIns] ([HabitId], [Date]);
CREATE INDEX [IX_Rewards_UserId] ON [Rewards] ([UserId]);
CREATE INDEX [IX_Redemptions_UserId] ON [Redemptions] ([UserId]);
GO
