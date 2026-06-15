/* =====================================================================
   CINEPLEX — Database schema (SQL Server)
   Target: default instance (Server=.)  Database: CinePlexDb
   Run:    sqlcmd -S . -E -C -i Database\01_Schema.sql
   Re-runnable: drops and recreates all tables.
   ===================================================================== */
IF DB_ID('CinePlexDb') IS NULL
    CREATE DATABASE CinePlexDb;
GO
USE CinePlexDb;
GO
-- Required for the PERSISTED computed column (Capacity) and good practice overall.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- Drop in dependency order ------------------------------------------------
DROP TABLE IF EXISTS Payments;
DROP TABLE IF EXISTS BookingSeats;
DROP TABLE IF EXISTS Bookings;
DROP TABLE IF EXISTS Showtimes;
DROP TABLE IF EXISTS Seats;
DROP TABLE IF EXISTS CinemaHalls;
DROP TABLE IF EXISTS Movies;
DROP TABLE IF EXISTS Users;
GO

CREATE TABLE Users (
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    FullName      NVARCHAR(100)  NOT NULL,
    Email         NVARCHAR(150)  NOT NULL UNIQUE,
    PasswordHash  NVARCHAR(256)  NOT NULL,
    PasswordSalt  NVARCHAR(256)  NOT NULL,
    Role          NVARCHAR(20)   NOT NULL DEFAULT 'Customer',
    CreatedAt     DATETIME       NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Movies (
    MovieId         INT IDENTITY(1,1) PRIMARY KEY,
    Title           NVARCHAR(150)  NOT NULL,
    Genre           NVARCHAR(50)   NULL,
    DurationMinutes INT            NULL,
    Rating          DECIMAL(3,1)   NULL,
    ReleaseDate     DATE           NULL,
    Synopsis        NVARCHAR(MAX)  NULL,
    PosterPath      NVARCHAR(260)  NULL,
    Status          NVARCHAR(20)   NOT NULL DEFAULT 'NowPlaying',
    IsVisible       BIT            NOT NULL DEFAULT 1,
    IsFeatured      BIT            NOT NULL DEFAULT 0,
    CreatedAt       DATETIME       NOT NULL DEFAULT GETDATE()
);

CREATE TABLE CinemaHalls (
    HallId            INT IDENTITY(1,1) PRIMARY KEY,
    Name              NVARCHAR(100) NOT NULL,
    NumberOfRows      INT           NOT NULL,
    SeatsPerRow       INT           NOT NULL,
    VipRowsDefinition NVARCHAR(100) NULL,
    Capacity          AS (NumberOfRows * SeatsPerRow) PERSISTED,
    Features          NVARCHAR(200) NULL,
    CreatedAt         DATETIME      NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Seats (
    SeatId     INT IDENTITY(1,1) PRIMARY KEY,
    HallId     INT          NOT NULL FOREIGN KEY REFERENCES CinemaHalls(HallId),
    RowLabel   NVARCHAR(5)  NOT NULL,
    SeatNumber INT          NOT NULL,
    SeatType   NVARCHAR(20) NOT NULL DEFAULT 'Standard',
    CONSTRAINT UQ_Seat UNIQUE (HallId, RowLabel, SeatNumber)
);

CREATE TABLE Showtimes (
    ShowtimeId INT IDENTITY(1,1) PRIMARY KEY,
    MovieId    INT           NOT NULL FOREIGN KEY REFERENCES Movies(MovieId),
    HallId     INT           NOT NULL FOREIGN KEY REFERENCES CinemaHalls(HallId),
    ShowDate   DATE          NOT NULL,
    ShowTime   TIME          NOT NULL,
    Format     NVARCHAR(50)  NULL,
    BasePrice  DECIMAL(10,2) NOT NULL,
    VipPrice   DECIMAL(10,2) NOT NULL
);

CREATE TABLE Bookings (
    BookingId        INT IDENTITY(1,1) PRIMARY KEY,
    BookingReference NVARCHAR(30)  NOT NULL UNIQUE,
    UserId           INT           NOT NULL FOREIGN KEY REFERENCES Users(UserId),
    ShowtimeId       INT           NOT NULL FOREIGN KEY REFERENCES Showtimes(ShowtimeId),
    BookingDate      DATETIME      NOT NULL DEFAULT GETDATE(),
    Status           NVARCHAR(20)  NOT NULL DEFAULT 'Upcoming',
    TotalAmount      DECIMAL(10,2) NOT NULL
);

CREATE TABLE BookingSeats (
    BookingSeatId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId     INT NOT NULL FOREIGN KEY REFERENCES Bookings(BookingId),
    SeatId        INT NOT NULL FOREIGN KEY REFERENCES Seats(SeatId),
    ShowtimeId    INT NOT NULL FOREIGN KEY REFERENCES Showtimes(ShowtimeId),
    CONSTRAINT UQ_SeatPerShow UNIQUE (ShowtimeId, SeatId)   -- blocks double-booking
);

CREATE TABLE Payments (
    PaymentId      INT IDENTITY(1,1) PRIMARY KEY,
    BookingId      INT           NOT NULL UNIQUE FOREIGN KEY REFERENCES Bookings(BookingId),
    CardholderName NVARCHAR(100) NOT NULL,
    CardLast4      NVARCHAR(4)   NOT NULL,
    Subtotal       DECIMAL(10,2) NOT NULL,
    BookingFee     DECIMAL(10,2) NOT NULL,
    Vat            DECIMAL(10,2) NOT NULL,
    Total          DECIMAL(10,2) NOT NULL,
    PaymentStatus  NVARCHAR(20)  NOT NULL DEFAULT 'Paid',
    PaidAt         DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

PRINT 'CinePlexDb schema created.';
GO
