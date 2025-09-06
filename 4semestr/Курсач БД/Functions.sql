-- Теперь можно заново выполнять скрипт создания функций
USE TransportApp;
GO

--=== ФУНКЦИИ ===

-- 1. Полное имя пользователя
GO
CREATE FUNCTION dbo.fn_GetFullUserName(@UserID INT)
RETURNS NVARCHAR(300)
AS
BEGIN
    DECLARE @FullName NVARCHAR(300);

    SELECT 
        @FullName = CONCAT(U.UserSurname, ' ', U.UserName, ' ', ISNULL(U.UserMiddleName, ''))
    FROM auth.Users AS U
    WHERE U.UserID = @UserID;

    RETURN @FullName;
END;


-- 2. Количество отзывов пользователя
GO
CREATE FUNCTION dbo.fn_GetUserReviewCount(@UserID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;

    SELECT @Count = COUNT(*)
    FROM reviews.Reviews
    WHERE RevUserID = @UserID;

    RETURN @Count;
END;

-- 3. Количество активных объявлений поставщика
GO
CREATE FUNCTION dbo.fn_UserActiveOffers(@UserID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;

    SELECT @Count = COUNT(*)
    FROM transport.Transport_offers
    WHERE TOffUserID = @UserID
      AND TOffDateTime > GETDATE();

    RETURN ISNULL(@Count, 0);
END;


-- 4. Количество уведомлений пользователя
GO
CREATE FUNCTION dbo.fn_UserNotificationCount(
    @UserID INT,
    @OnlyUnread BIT = 0
)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;

    SELECT @Count = COUNT(*)
    FROM interaction.Notifications
    WHERE NoteUserID = @UserID
      AND (@OnlyUnread = 0 OR NoteStatus = 'Unread');

    RETURN @Count;
END;

-- 5. Дни до окончания лицензии поставщика
GO
CREATE FUNCTION dbo.fn_SupplierLicenseDaysLeft(@UserID INT)
RETURNS INT
AS
BEGIN
    DECLARE @DaysLeft INT;

    SELECT @DaysLeft = DATEDIFF(
        DAY,
        GETDATE(),
        S.SupLicenseExp
    )
    FROM suppliers.Suppliers AS S
    WHERE S.SupUserID = @UserID;

    RETURN ISNULL(@DaysLeft, -1);
END;


-- 6. Средний рейтинг пользователя по его объявлениям
GO
CREATE FUNCTION dbo.fn_GetUserAvgRating(@UserID INT)
RETURNS FLOAT
AS
BEGIN
    DECLARE @Rating FLOAT;

    SELECT @Rating = AVG(CAST(R.RevRating AS FLOAT))
    FROM reviews.Reviews AS R
    JOIN transport.Transport_offers AS T
      ON R.RevAdID = T.TOffID
    WHERE T.TOffUserID = @UserID;

    RETURN ISNULL(@Rating, 0);
END;


-- 7. Является ли пользователь поставщиком
GO
CREATE FUNCTION dbo.fn_IsUserSupplier(@UserID INT)
RETURNS BIT
AS
BEGIN
    DECLARE @IsSupplier BIT = 0;

    IF EXISTS (
        SELECT 1
        FROM auth.Roles
        WHERE auth.Roles.RoleID = (select auth.Users.UserRoleID from auth.Users where auth.Users.UserID = @UserID) 
    )
        SET @IsSupplier = 1;

    RETURN @IsSupplier;
END;


-- 8. Название роли пользователя
GO
CREATE FUNCTION dbo.fn_GetUserRoleName(@UserID INT)
RETURNS NVARCHAR(100)
AS
BEGIN
    DECLARE @RoleName NVARCHAR(100);

    SELECT @RoleName = R.RoleName
    FROM auth.Users AS U
    JOIN auth.Roles AS R
      ON U.UserRoleID = R.RoleID
    WHERE U.UserID = @UserID;

    RETURN ISNULL(@RoleName, 'Unknown');
END;


-- 9. Общая сумма успешных платежей пользователя
GO
CREATE FUNCTION dbo.fn_TotalPaymentsByUser(@UserID INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @Total DECIMAL(10,2);

    SELECT @Total = SUM(P.PayAmount)
    FROM finance.Payments AS P
    WHERE P.PayUserID = @UserID
      AND P.PayStatus = 'Completed';

    RETURN ISNULL(@Total, 0);
END;


-- 10. Количество открытых тикетов пользователя
GO
CREATE FUNCTION dbo.fn_OpenedTickets(@UserID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;

    SELECT @Count = COUNT(*)
    FROM interaction.Support_tickets AS T
    WHERE T.SupTicketUserID = @UserID
      AND T.SupTicketStatus NOT IN ('Resolved', 'Closed');

    RETURN ISNULL(@Count, 0);
END;


-- 11. Количество активных жалоб на пользователя
GO
CREATE FUNCTION dbo.fn_ActiveComplaintsAgainst(@UserID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;

    SELECT @Count = COUNT(*)
    FROM interaction.Complaints AS C
    WHERE C.ComTargetID = @UserID
      AND C.ComStatus NOT IN ('Resolved', 'Closed');

    RETURN ISNULL(@Count, 0);
END;
GO
-- Количество отзывов для объявления
CREATE FUNCTION dbo.fn_CountReviewsForOffer(@TOffID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;
    SELECT @Count = COUNT(*)
    FROM reviews.Reviews
    WHERE RevAdID = @TOffID;
    RETURN ISNULL(@Count, 0);
END;
GO

-- Средний рейтинг объявления
CREATE FUNCTION dbo.fn_GetOfferAvgRating(@TOffID INT)
RETURNS FLOAT
AS
BEGIN
    DECLARE @Avg FLOAT;
    SELECT @Avg = AVG(CAST(RevRating AS FLOAT))
    FROM reviews.Reviews
    WHERE RevAdID = @TOffID;
    RETURN ISNULL(@Avg, 0);
END;
GO
-- Активно ли объявление

CREATE FUNCTION dbo.fn_IsOfferActive(@TOffID INT)
RETURNS BIT
AS
BEGIN
    DECLARE @IsActive BIT = 0;
    IF EXISTS (
        SELECT 1
        FROM transport.Transport_offers
        WHERE TOffID = @TOffID
          AND TOffDateTime > GETDATE()
    )
        SET @IsActive = 1;
    RETURN @IsActive;
END;
GO

-- Дней до отправления 
CREATE FUNCTION dbo.fn_DaysUntilOffer(@TOffID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Days INT;
    SELECT @Days = DATEDIFF(
        DAY,
        GETDATE(),
        TOffDateTime
    )
    FROM transport.Transport_offers
    WHERE TOffID = @TOffID;
    RETURN ISNULL(@Days, -1);
END;
GO

--  Дней с момента последнего входа 
CREATE FUNCTION dbo.fn_DaysSinceLastLogin(@UserID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Days INT;
    SELECT @Days = DATEDIFF(
        DAY,
        U.UserLastLogin,
        GETDATE()
    )
    FROM auth.Users AS U
    WHERE U.UserID = @UserID;
    RETURN ISNULL(@Days, -1);
END;
GO


-- Количество ответов на отзыв
CREATE FUNCTION dbo.fn_CountResponsesForReview(@RevID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;
    SELECT @Count = COUNT(*)
    FROM reviews.ResponsesToReviews
    WHERE RtrReviewID = @RevID;
    RETURN ISNULL(@Count, 0);
END;
GO

-- Количество диалогов 

CREATE FUNCTION dbo.fn_GetUserDialogCount(@UserID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;
    SELECT @Count = COUNT(*)
    FROM interaction.Dialogs
    WHERE DialogUser1ID = @UserID;
    RETURN ISNULL(@Count, 0);
END;
GO

-- Количество непрочитанных сообщений 
CREATE FUNCTION dbo.fn_GetUnreadMessagesCount(@UserID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;
    SELECT @Count = COUNT(*)
    FROM interaction.Messages
    WHERE MesReceiverID = @UserID
      AND MesReading = 0;
    RETURN ISNULL(@Count, 0);
END;
GO


-- Количество не прошедших платежей пользователя

CREATE FUNCTION dbo.fn_GetPendingPaymentsCount(@UserID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;
    SELECT @Count = COUNT(*)
    FROM finance.Payments AS P
    WHERE P.PayUserID = @UserID
      AND P.PayStatus <> 'Completed';
    RETURN ISNULL(@Count, 0);
END;
GO
CREATE FUNCTION fn_GetUserLastActivity (@UserID INT)
RETURNS DATETIME
AS
BEGIN
    DECLARE @LastLogin DATETIME = (SELECT UserLastLogin FROM auth.Users WHERE UserID = @UserID);
    DECLARE @LastMessage DATETIME = (SELECT MAX(MesSentAt) FROM interaction.Messages WHERE MesSenderID = @UserID);
    DECLARE @LastReview DATETIME = (SELECT MAX(RevCreatedAt) FROM reviews.Reviews WHERE RevUserID = @UserID);
    DECLARE @LastPayment DATETIME = (SELECT MAX(PayData) FROM finance.Payments WHERE PayUserID = @UserID);

    RETURN (
        SELECT MAX(d) FROM (
            VALUES (@LastLogin), (@LastMessage), (@LastReview), (@LastPayment)
        ) AS AllDates(d)
    );
END;
GO

--==ТЕСТ==

SELECT dbo.fn_GetFullUserName(1) AS FullName;

SELECT dbo.fn_GetUserReviewCount(1) AS ReviewCount;

SELECT dbo.fn_UserActiveOffers(1) AS ActiveOffers;

SELECT dbo.fn_UserNotificationCount(1, 1) AS UnreadNotifications;

SELECT dbo.fn_SupplierLicenseDaysLeft(1) AS DaysLeft;

SELECT dbo.fn_GetUserAvgRating(1) AS AvgRating;

SELECT dbo.fn_IsUserSupplier(3) AS IsSupplier;

SELECT dbo.fn_GetUserRoleName(1) AS RoleName;

SELECT dbo.fn_TotalPaymentsByUser(1) AS TotalPayments;

SELECT dbo.fn_OpenedTickets(1) AS OpenedTickets;

SELECT dbo.fn_ActiveComplaintsAgainst(1) AS ActiveComplaints;

SELECT dbo.fn_CountReviewsForOffer(1) AS ReviewsForOffer_1;

SELECT dbo.fn_GetOfferAvgRating(1) AS OfferAvgRating_1;

SELECT dbo.fn_IsOfferActive(1) AS IsOffer1Active;

SELECT dbo.fn_DaysUntilOffer(1) AS DaysUntilOffer_1;

SELECT dbo.fn_DaysSinceLastLogin(1) AS DaysSinceLastLogin_1;

SELECT dbo.fn_CountResponsesForReview(1) AS ResponsesForReview_1;

SELECT dbo.fn_GetUserDialogCount(1) AS DialogCount_1;

SELECT dbo.fn_GetUnreadMessagesCount(1) AS UnreadMessages_1;

SELECT dbo.fn_GetPendingPaymentsCount(1) AS PendingPayments_1;