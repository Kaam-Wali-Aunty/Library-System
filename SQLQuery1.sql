
CREATE TABLE Students
(
    StudentID INT PRIMARY KEY IDENTITY(1,1),
    UniversityID VARCHAR(20) UNIQUE NOT NULL,
    FirstName VARCHAR(50),
    LastName VARCHAR(50),
    Email VARCHAR(100),
    password varchar(50),
    Status VARCHAR(20) DEFAULT 'Active'
);

CREATE TABLE Books
(
    BookID INT IDENTITY(1001,1) PRIMARY KEY,

    ISBN VARCHAR(20) NOT NULL UNIQUE,

    Title NVARCHAR(200) NOT NULL,

    Author NVARCHAR(100) NOT NULL,

    Genre NVARCHAR(50),

    Publisher NVARCHAR(100),

    PublishYear INT,

    Quantity INT NOT NULL DEFAULT 1
        CHECK (Quantity >= 0),

    AvailableCopies INT NOT NULL DEFAULT 1
        CHECK (AvailableCopies >= 0),

    QRCode VARBINARY(MAX),

    IsActive BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Transactions
(
    TransactionID INT PRIMARY KEY IDENTITY(1000,1),

    StudentID INT NOT NULL,
    BookID INT NOT NULL,

    IssueDate DATETIME DEFAULT GETDATE(),
    DueDate DATETIME NOT NULL,

    ReturnDate DATETIME NULL,

    FOREIGN KEY (StudentID)
    REFERENCES Students(StudentID),

    FOREIGN KEY (BookID)
    REFERENCES Books(BookID)
);

CREATE TABLE Notifications
(
    NotificationID INT PRIMARY KEY IDENTITY(1,1),

    StudentID INT NOT NULL,

    Message VARCHAR(500),

    CreatedAt DATETIME DEFAULT GETDATE(),

    IsRead BIT DEFAULT 0,

    FOREIGN KEY(StudentID)
    REFERENCES Students(StudentID)
);

CREATE TABLE Admin
(
    AdminID INT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL,
    Password VARCHAR(50) NOT NULL
);

INSERT INTO Admin (AdminID, Username, Password)
VALUES (1001, 'admin', 'admin123');

SELECT * FROM Admin;
ALTER TABLE Students
ADD TotalFine DECIMAL(10,2) DEFAULT 0;

ALTER TABLE Transactions
ADD FineAmount DECIMAL(10,2) DEFAULT 0,
    FinePaid BIT DEFAULT 0,
    Status VARCHAR(20) DEFAULT 'Issued';

ALTER TABLE Books
ADD Quantity INT DEFAULT 1;

ALTER TABLE Students
ADD Department VARCHAR(100) NULL;

ALTER TABLE Admin
ADD Branch VARCHAR(100) NULL;
 
select * from admin;


DROP TABLE IF EXISTS Books;
GO


