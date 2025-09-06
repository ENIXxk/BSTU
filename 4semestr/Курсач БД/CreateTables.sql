--create Database TransportApp;
use TransportApp;
ALTER TABLE transport.Transport_offers
ADD BookedByUsersID NVARCHAR(MAX);
ALTER TABLE transport.Transport_offers
ADD TOffIsActive BIT DEFAULT 1;



-- Таблица Roles
CREATE TABLE Roles (
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(100) NOT NULL,
    RolePerms NVARCHAR(MAX)
);
INSERT INTO Roles (RoleName, RolePerms) 
VALUES 
    ('Admin', 'Полные права на управление системой'),
    ('Supplier', 'Права поставщика транспорта'),
    ('User', 'Права обычного пользователя');
select * from Roles;
 
-- Таблица Users 
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    UserRoleID INT FOREIGN KEY REFERENCES Roles(RoleID),
    UserSurname NVARCHAR(100),
    UserName NVARCHAR(100),
    UserMiddleName NVARCHAR(100),
    UserGender CHAR(1),
    UserEmail NVARCHAR(255) UNIQUE,
    UserPhoneNumber NVARCHAR(20),
    UserCreatedAt DATETIME DEFAULT GETDATE(),
    UserLastLogin DATETIME,
    UserPassword NVARCHAR(MAX)
);

-- Таблица Transport_offers
CREATE TABLE Transport_offers (
    TOffID INT IDENTITY(1,1) PRIMARY KEY,
    TOffUserID INT FOREIGN KEY REFERENCES Users(UserID),
    TOffTitle NVARCHAR(255),
    TOffAttachments NVARCHAR(MAX),
    TOffDescription NVARCHAR(MAX),
    TOffCurrency NVARCHAR(10),
    TOffCreatedAt DATETIME DEFAULT GETDATE(),
    TOffDateTime DATETIME,
    VehicleType NVARCHAR(100),
    Capacity NVARCHAR(50),
    LicensePlate NVARCHAR(50),
    StartLocation NVARCHAR(255),
    EndLocation NVARCHAR(255),
    DriverName NVARCHAR(100)
);

-- Таблица Suppliers
CREATE TABLE Suppliers (
    SupID INT IDENTITY(1,1) PRIMARY KEY,
    SupUserID INT FOREIGN KEY REFERENCES Users(UserID),
    SupCompanyName NVARCHAR(255),
    SupLegalType NVARCHAR(50),
    SupTaxNumber NVARCHAR(20),
    SupLicenseNumber NVARCHAR(50),
    SupLicenseExp DATE,
    SupAdress NVARCHAR(MAX),
    SupFleetSize INT,
    SupInsuranceInfo NVARCHAR(MAX),
    SupRating FLOAT,
    SupJoinedDate DATE,
    SupDocuments NVARCHAR(MAX),
    SupContactPhone NVARCHAR(20),
    SupContactEmail NVARCHAR(255),
    SupEmergencyPhone NVARCHAR(20)
);

-- Таблица Reviews
CREATE TABLE Reviews (
    RevID INT IDENTITY(1,1) PRIMARY KEY,
    RevAdID INT FOREIGN KEY REFERENCES Transport_offers(TOffID),
    RevUserID INT FOREIGN KEY REFERENCES Users(UserID),
    RevRating INT,
    RevComment NVARCHAR(MAX),
    RevCreatedAt DATETIME DEFAULT GETDATE(),
    RevLastUpdatedAt DATETIME
);

-- Таблица ResponsesToReviews
CREATE TABLE ResponsesToReviews (
    RtrID INT IDENTITY(1,1) PRIMARY KEY,
    RtrReviewID INT FOREIGN KEY REFERENCES Reviews(RevID),
    RtrUserID INT FOREIGN KEY REFERENCES Users(UserID),
    RtrTitle NVARCHAR(255),
    RtrDescription NVARCHAR(MAX),
    RtrAttachments NVARCHAR(MAX),
    RtrCreatedAt DATETIME DEFAULT GETDATE(),
    RtrEditedAt DATETIME,
    RtrIsPublic BIT DEFAULT 1
);

-- Таблица Vehicle_documents
CREATE TABLE Vehicle_documents (
    DocID INT IDENTITY(1,1) PRIMARY KEY,
    VehicleID INT FOREIGN KEY REFERENCES Transport_offers(TOffID),
    DocType NVARCHAR(100),
    DocNumber NVARCHAR(100),
    IssueDate DATE,
    ExpiryDate DATE,
    Status NVARCHAR(50)
);

-- Таблица Notifications
CREATE TABLE Notifications (
    NoteID INT IDENTITY(1,1) PRIMARY KEY,
    NoteUserID INT FOREIGN KEY REFERENCES Users(UserID),
    NoteType NVARCHAR(100),
    NoteIsEnabled BIT DEFAULT 1,
    NoteCreatedAt DATETIME DEFAULT GETDATE(),
    NoteStatus NVARCHAR(50)
);

-- Таблица Payments
CREATE TABLE Payments (
    PayID INT IDENTITY(1,1) PRIMARY KEY,
    PayTOffID INT FOREIGN KEY REFERENCES Transport_offers(TOffID),
    PayUserID INT FOREIGN KEY REFERENCES Users(UserID),
    PayAmount DECIMAL(10, 2),
    PayCurrency NVARCHAR(10),
    PayData DATETIME DEFAULT GETDATE(),
    PayStatus NVARCHAR(50)
);

-- Таблица Support_tickets
CREATE TABLE Support_tickets (
    SupTicketID INT IDENTITY(1,1) PRIMARY KEY,
    SupTicketUserID INT FOREIGN KEY REFERENCES Users(UserID),
    SupTicketSubject NVARCHAR(255),
    SupTicketDescription NVARCHAR(MAX),
    SupTicketAttachments NVARCHAR(MAX),
    SupTicketStatus NVARCHAR(50),
    SupTicketCreatedAt DATETIME DEFAULT GETDATE(),
    SupTicketResolvedAt DATETIME,
    SupWhoRespondedID INT FOREIGN KEY REFERENCES Users(UserID)
);

-- Таблица Dialogs
CREATE TABLE Dialogs (
    DialogID INT IDENTITY(1,1) PRIMARY KEY,
    DialogUser1ID INT FOREIGN KEY REFERENCES Users(UserID),
    DialogLastMesTime DATETIME
);

-- Таблица Messages
CREATE TABLE Messages (
    MesID INT IDENTITY(1,1) PRIMARY KEY,
    MesDialogID INT FOREIGN KEY REFERENCES Dialogs(DialogID),
    MesSenderID INT FOREIGN KEY REFERENCES Users(UserID),
    MesReceiverID INT FOREIGN KEY REFERENCES Users(UserID),
    MesContent NVARCHAR(MAX),
    MesAttachments NVARCHAR(MAX),
    MesSentAt DATETIME DEFAULT GETDATE(),
    MesReading BIT DEFAULT 0
);

-- Таблица Complaints
CREATE TABLE Complaints (
    ComID INT IDENTITY(1,1) PRIMARY KEY,
    ComUserID INT FOREIGN KEY REFERENCES Users(UserID),
    ComResolvedByID INT FOREIGN KEY REFERENCES Users(UserID),
    ComTargetID INT,
    ComType NVARCHAR(50),
    ComReason NVARCHAR(MAX),
    ComDescription NVARCHAR(MAX),
    ComStatus NVARCHAR(50),
    ComCreatedAt DATETIME DEFAULT GETDATE(),
    ComResolvedAt DATETIME
);

