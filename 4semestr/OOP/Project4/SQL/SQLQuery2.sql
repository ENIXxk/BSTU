use GameStoreWPF;
create table All_Games(Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    Price DECIMAL(18, 2) NOT NULL,
    Rating FLOAT,
    Category NVARCHAR(100),
    Size NVARCHAR(50),
    CountryOfOrigin NVARCHAR(100),
    Discount FLOAT,
    IsAvailable BIT,
    ImageUrls NVARCHAR(MAX),
    RelatedProducts NVARCHAR(MAX),
    NumberOfPurchases INT
);