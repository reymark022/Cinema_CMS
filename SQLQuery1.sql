-- 1. Create Cinema Branches Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Cinemas' AND xtype='U')
CREATE TABLE Cinemas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Location NVARCHAR(255) NOT NULL,
    ContactNumber NVARCHAR(20) NULL
);

-- 2. Create Halls Table (Rooms inside Cinemas)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Halls' AND xtype='U')
CREATE TABLE Halls (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CinemaId INT NOT NULL,
    Name NVARCHAR(50) NOT NULL,
    HallType NVARCHAR(50) NULL, -- Standard, VIP, IMAX, etc.
    TotalRows INT NOT NULL,
    SeatsPerRow INT NOT NULL,
    IsMaintenance BIT DEFAULT 0,
    CONSTRAINT FK_Halls_Cinemas FOREIGN KEY (CinemaId) REFERENCES Cinemas(Id) ON DELETE CASCADE
);

-- 3. Create Blocked Seats Table (For Maintenance Mode)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='BlockedSeats' AND xtype='U')
CREATE TABLE BlockedSeats (
    Id INT PRIMARY KEY IDENTITY(1,1),
    HallId INT NOT NULL,
    SeatNumber NVARCHAR(10) NOT NULL, -- e.g., 'A1', 'B5'
    CONSTRAINT FK_BlockedSeats_Halls FOREIGN KEY (HallId) REFERENCES Halls(Id) ON DELETE CASCADE
);

-- 4. Create Movie Schedules Table (The link between Movie, Time, and Hall)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='MovieSchedules' AND xtype='U')
CREATE TABLE MovieSchedules (
    Id INT PRIMARY KEY IDENTITY(1,1),
    MovieId INT NOT NULL,
    HallId INT NOT NULL,
    ShowTime DATETIME NOT NULL,
    TicketPrice DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Schedules_Movies FOREIGN KEY (MovieId) REFERENCES Movies(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Schedules_Halls FOREIGN KEY (HallId) REFERENCES Halls(Id) ON DELETE CASCADE
);