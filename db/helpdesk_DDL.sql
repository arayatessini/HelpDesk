CREATE TABLE Users (
    Id UNIQUEIDENTIFIER NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    DisplayName NVARCHAR(100) NOT NULL,

    CONSTRAINT PK_Users
        PRIMARY KEY (Id),

    CONSTRAINT UQ_Users_Email
        UNIQUE (Email)
);

CREATE TABLE Tickets (
    Id UNIQUEIDENTIFIER NOT NULL,
    Title NVARCHAR(120) NOT NULL,
    Description NVARCHAR(2000) NOT NULL,
    Priority INT NOT NULL,
    Status INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    CreatedBy UNIQUEIDENTIFIER NOT NULL,

    CONSTRAINT PK_Tickets
        PRIMARY KEY (Id),

    CONSTRAINT FK_Tickets_Users_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES Users(Id)
);

CREATE TABLE Comments (
    Id UNIQUEIDENTIFIER NOT NULL,
    TicketId UNIQUEIDENTIFIER NOT NULL,
    Text NVARCHAR(1000) NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    CreatedBy UNIQUEIDENTIFIER NOT NULL,

    CONSTRAINT PK_Comments
        PRIMARY KEY (Id),

    CONSTRAINT FK_Comments_Tickets_TicketId
        FOREIGN KEY (TicketId)
        REFERENCES Tickets(Id),

    CONSTRAINT FK_Comments_Users_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES Users(Id)
);