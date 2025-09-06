Use GameStoreWPF;
GO
CREATE PROCEDURE SearchGames
    @SearchPattern NVARCHAR(100)
AS
BEGIN
    SELECT * FROM All_Games 
    WHERE FullName LIKE @SearchPattern 
       OR Description LIKE @SearchPattern 
       OR Category LIKE @SearchPattern 
       OR CountryOfOrigin LIKE @SearchPattern;
END;
