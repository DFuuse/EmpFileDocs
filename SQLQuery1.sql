CREATE TABLE Users
(
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100),
    Password NVARCHAR(100),
    Role NVARCHAR(50)
);

CREATE TABLE Documents
(
    DocumentId INT PRIMARY KEY IDENTITY(1,1),

    UserId INT, 
    DocumentNameId INT,
    FilePath NVARCHAR(500),

    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (DocumentNameId) REFERENCES DocumentNames(DocumentNameId)
);

CREATE PROCEDURE InsertDocument
    @UserId INT,
    @DocumentNameId INT,
    @FilePath NVARCHAR(500)
AS
BEGIN
    INSERT INTO Documents (UserId, DocumentNameId, FilePath)
    VALUES (@UserId, @DocumentNameId, @FilePath)
END

CREATE TABLE DocumentNames
(
    DocumentNameId INT PRIMARY KEY IDENTITY(1,1),
    DocumentName NVARCHAR(255) NOT NULL
);
select * from DocumentNames;
select * from users;
select * from Documents;


      