-- Create the Database
CREATE DATABASE NasaApodDB;
GO
-- Use the Database
USE NasaApodDB;
GO
-- Create the Table to store the APOD data
CREATE TABLE ApodData (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ApodDate DATE NOT NULL UNIQUE, 
    Title NVARCHAR(255),
    Explanation NVARCHAR(MAX),
    Url NVARCHAR(MAX),
    MediaType NVARCHAR(50),
    ServiceVersion NVARCHAR(50),
    SavedAt DATETIME DEFAULT GETDATE() 
);


-- SELECT * FROM ApodData;
-- TRUNCATE TABLE ApodData;