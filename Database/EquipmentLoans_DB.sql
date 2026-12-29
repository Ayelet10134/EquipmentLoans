-- =============================================
--  EquipmentLoans - Database creation script
--  Run this in SSMS (SQL Server Management Studio)
-- =============================================

-- 1) Create the database (a "container" for all our tables)
IF DB_ID('EquipmentLoans') IS NULL
    CREATE DATABASE EquipmentLoans;
GO

USE EquipmentLoans;
GO

-- 2) Categories - types of equipment (Camera, Tripod, Laptop...)
CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,   -- IDENTITY = SQL gives the number automatically
    Name       NVARCHAR(50) NOT NULL UNIQUE      -- no two categories with the same name
);

-- 3) Items - the equipment itself (our MAIN entity, full CRUD)
CREATE TABLE Items (
    ItemId        INT IDENTITY(1,1) PRIMARY KEY,
    Name          NVARCHAR(100) NOT NULL,
    SerialNumber  NVARCHAR(50)  NOT NULL UNIQUE,
    CategoryId    INT           NOT NULL,
    PurchaseDate  DATE          NOT NULL,
    Status        NVARCHAR(20)  NOT NULL DEFAULT 'Available',
    Description   NVARCHAR(500) NULL,            -- NULL = this field is optional

    CONSTRAINT FK_Items_Categories
        FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId),

    -- Status can only be one of these values
    CONSTRAINT CK_Items_Status
        CHECK (Status IN ('Available', 'InRepair', 'Retired'))
);

-- 4) Members - the people who borrow equipment
CREATE TABLE Members (
    MemberId  INT IDENTITY(1,1) PRIMARY KEY,
    FullName  NVARCHAR(100) NOT NULL,
    Email     NVARCHAR(100) NOT NULL UNIQUE,
    Phone     NVARCHAR(20)  NULL,
    JoinDate  DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE)
);

-- 5) Loans - who borrowed which item, and when
--    This table CONNECTS Items and Members
CREATE TABLE Loans (
    LoanId      INT IDENTITY(1,1) PRIMARY KEY,
    ItemId      INT  NOT NULL,
    MemberId    INT  NOT NULL,
    LoanDate    DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    DueDate     DATE NOT NULL,                   -- when it should be returned
    ReturnDate  DATE NULL,                       -- NULL = not returned yet (loan is open)

    CONSTRAINT FK_Loans_Items
        FOREIGN KEY (ItemId) REFERENCES Items(ItemId),
    CONSTRAINT FK_Loans_Members
        FOREIGN KEY (MemberId) REFERENCES Members(MemberId),

    CONSTRAINT CK_Loans_Dates CHECK (DueDate >= LoanDate)
);
GO

-- Only ONE open loan (ReturnDate IS NULL) per item.
-- Protects against two requests lending the same item at the same moment.
CREATE UNIQUE INDEX UX_Loans_OneOpenLoanPerItem
    ON Loans(ItemId)
    WHERE ReturnDate IS NULL;
GO

-- =============================================
--  Sample data, so we have something to see
-- =============================================
INSERT INTO Categories (Name) VALUES
    ('Camera'), ('Tripod'), ('Laptop'), ('Microphone');

INSERT INTO Items (Name, SerialNumber, CategoryId, PurchaseDate, Status, Description) VALUES
    ('Canon EOS 250D',   'CAM-001', 1, '2024-03-10', 'Available', 'Includes 18-55mm lens'),
    ('Nikon D3500',      'CAM-002', 1, '2023-11-02', 'InRepair',  NULL),
    ('Manfrotto Tripod', 'TRI-001', 2, '2024-01-15', 'Available', NULL),
    ('Dell Latitude',    'LAP-001', 3, '2022-09-01', 'Available', '16GB RAM'),
    ('Rode VideoMic',    'MIC-001', 4, '2024-06-20', 'Available', NULL);

INSERT INTO Members (FullName, Email, Phone, JoinDate) VALUES
    ('Dana Cohen', 'dana@example.com', '050-1111111', '2025-01-05'),
    ('Noa Levi',   'noa@example.com',  '052-2222222', '2025-02-12'),
    ('Maya Katz',  'maya@example.com', NULL,          '2025-03-20');

-- One returned loan and one open loan
INSERT INTO Loans (ItemId, MemberId, LoanDate, DueDate, ReturnDate) VALUES
    (1, 1, '2026-11-01', '2026-11-10', '2026-11-09'),
    (3, 2, '2026-12-01', '2026-12-14', NULL);
GO

-- Quick check: show everything
SELECT * FROM Categories;
SELECT * FROM Items;
SELECT * FROM Members;
SELECT * FROM Loans;
