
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
    BookID INT PRIMARY KEY IDENTITY(1,1),
    ISBN VARCHAR(50),
    Title VARCHAR(200),
    Author VARCHAR(100),
    Genre Varchar(50),
    QRCode image,
    IsAvailable BIT DEFAULT 1
);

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
select * from Students;