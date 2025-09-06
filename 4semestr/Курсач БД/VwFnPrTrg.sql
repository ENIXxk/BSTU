USE TransportApp;
--===ПРЕДСТАВЛЕНИЯ===
-- Пользователи с ролями
go
CREATE VIEW vw_UsersWithRoles AS
SELECT 
    U.UserID, 
    U.UserSurname, 
    U.UserName, 
    U.UserEmail, 
    R.RoleName
FROM auth.Users U
JOIN auth.Roles R ON U.UserRoleID = R.RoleID;

-- Активные объявления с поставщиками
go
CREATE VIEW vw_ActiveTransportOffers AS
SELECT 
    T.TOffID, 
    T.TOffTitle,
    T.TOffDescription,
    T.TOffCurrency,
    T.TOffCreatedAt,
    S.SupCompanyName,
    S.SupRating
FROM transport.Transport_offers T
LEFT JOIN suppliers.Suppliers S ON T.TOffUserID = S.SupUserID;

-- Последние отзывы по объявлениям
go
CREATE VIEW vw_LatestReviews AS
SELECT 
    R.RevID,
    R.RevAdID,
    T.TOffTitle,
    R.RevRating,
    R.RevComment,
    R.RevCreatedAt
FROM reviews.Reviews R
JOIN transport.Transport_offers T ON R.RevAdID = T.TOffID
WHERE R.RevCreatedAt > DATEADD(DAY, -30, GETDATE());


--==ПРОВЕРКА==
