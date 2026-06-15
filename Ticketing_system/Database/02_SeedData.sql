/* =====================================================================
   CINEPLEX — Seed data
   Run AFTER 01_Schema.sql:
       sqlcmd -S . -E -C -i Database\02_SeedData.sql
   Logins:  admin@cineplex.com / Admin@123   (Admin)
            customer@cineplex.com / Cust@123  (Customer)
   Password hashes below were produced by Ticketing.BLL.Security.PasswordHasher
   (PBKDF2 / SHA1 / 100000 iterations) so they verify against the running app.
   ===================================================================== */
USE CinePlexDb;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- Users -------------------------------------------------------------------
INSERT INTO Users (FullName, Email, PasswordHash, PasswordSalt, Role) VALUES
 (N'System Admin',  N'admin@cineplex.com',
  N'aiyT+XZLuIWAlfAi5JWUTZDjco3booJqa7AT2jfjydg=', N'KK5WwR+GwzBioVAExQvd6w==', N'Admin'),
 (N'Demo Customer', N'customer@cineplex.com',
  N'xUse8fAc4Evzz8cNPBYdbSdAPxa0rF77+FYd7zCdgZ4=', N'1yk2Os6zo914vXWuZYcXpQ==', N'Customer');
GO

-- Movies ------------------------------------------------------------------
INSERT INTO Movies (Title, Genre, DurationMinutes, Rating, ReleaseDate, Synopsis, Status, IsVisible, IsFeatured) VALUES
 (N'Interstellar Odyssey', N'Sci-Fi', 142, 8.4, '2024-03-01',
  N'When a mysterious rift opens at the edge of the solar system, a team of specialists must cross it.',
  N'NowPlaying', 1, 1),
 (N'Neon Vanguard: The Awakening', N'Action', 135, 7.9, '2024-02-10',
  N'In a world where digital consciousness is the only reality, one rogue program must fight back.',
  N'NowPlaying', 1, 0),
 (N'Echoes of the Void', N'Thriller', 118, 7.2, '2024-08-15',
  N'A deep-space salvage crew discovers something that should have stayed lost.',
  N'ComingSoon', 1, 0);
GO

-- Cinema hall + seats (Hall A: 8 rows x 10 seats, first 2 rows VIP) --------
INSERT INTO CinemaHalls (Name, NumberOfRows, SeatsPerRow, VipRowsDefinition, Features)
VALUES (N'Hall A', 8, 10, N'First 2 rows', N'IMAX, Dolby Atmos');
GO

DECLARE @HallId INT = (SELECT HallId FROM CinemaHalls WHERE Name = N'Hall A');
DECLARE @row INT = 0, @seat INT;
WHILE @row < 8
BEGIN
    SET @seat = 1;
    WHILE @seat <= 10
    BEGIN
        INSERT INTO Seats (HallId, RowLabel, SeatNumber, SeatType)
        VALUES (@HallId, CHAR(65 + @row), @seat,
                CASE WHEN @row < 2 THEN N'VIP' ELSE N'Standard' END);
        SET @seat += 1;
    END
    SET @row += 1;
END
GO

-- Showtimes for the featured movie in Hall A ------------------------------
DECLARE @MovieId INT = (SELECT MovieId FROM Movies WHERE Title = N'Interstellar Odyssey');
DECLARE @HallId  INT = (SELECT HallId  FROM CinemaHalls WHERE Name = N'Hall A');
INSERT INTO Showtimes (MovieId, HallId, ShowDate, ShowTime, Format, BasePrice, VipPrice) VALUES
 (@MovieId, @HallId, CAST(GETDATE() AS DATE),               '19:00', N'IMAX 4K',  12.00, 20.00),
 (@MovieId, @HallId, CAST(DATEADD(day,1,GETDATE()) AS DATE), '21:30', N'Standard', 10.00, 18.00);
GO

PRINT 'Seed data inserted.';
GO
