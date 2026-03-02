-- 1. Table for Theater Branches
CREATE TABLE Cinemas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Location NVARCHAR(MAX) NOT NULL,
    ContactDetails NVARCHAR(MAX)
);

-- 2. Table for Halls (Rooms)
CREATE TABLE Halls (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CinemaId INT NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    HallType NVARCHAR(50) DEFAULT 'Standard',
    TotalRows INT DEFAULT 5,
    SeatsPerRow INT DEFAULT 10,
    IsMaintenance BIT DEFAULT 0,
    FOREIGN KEY (CinemaId) REFERENCES Cinemas(Id) ON DELETE CASCADE
);

-- 3. Table for Blocked Seats (Maintenance Mode)
CREATE TABLE BlockedSeats (
    Id INT PRIMARY KEY IDENTITY(1,1),
    HallId INT NOT NULL,
    RowName NVARCHAR(5) NOT NULL,
    SeatNumber INT NOT NULL,
    Reason NVARCHAR(MAX),
    FOREIGN KEY (HallId) REFERENCES Halls(Id) ON DELETE CASCADE
);