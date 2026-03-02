-- 1. Create Movies Table
CREATE TABLE [dbo].[Movies] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Title] NVARCHAR(MAX) NOT NULL,
    [Synopsis] NVARCHAR(MAX) NULL,
    [Genre] NVARCHAR(100) NULL,
    [Runtime] INT NULL,
    [Language] NVARCHAR(50) NULL,
    [AgeRating] NVARCHAR(10) NULL,
    [ReleaseStatus] NVARCHAR(50) NULL,
    [PosterUrl] NVARCHAR(MAX) NULL,
    [BannerUrl] NVARCHAR(MAX) NULL,
    [TrailerUrl] NVARCHAR(MAX) NULL,
    [Director] NVARCHAR(100) NULL,
    [LeadCast] NVARCHAR(MAX) NULL,
    [Rating] FLOAT NULL
);

-- 2. Create BlockedSeats Table
CREATE TABLE [dbo].[BlockedSeats] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [HallId] INT NOT NULL,
    [RowName] NVARCHAR(5) NOT NULL,
    [SeatNumber] INT NOT NULL,
    [Reason] NVARCHAR(MAX) NULL
);

-- 3. Create MovieSchedules Table
CREATE TABLE [dbo].[MovieSchedules] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [MovieId] INT NOT NULL,
    [HallId] INT NOT NULL,
    [ShowTime] DATETIME NOT NULL,
    [TicketPrice] DECIMAL(18,2) NOT NULL
);