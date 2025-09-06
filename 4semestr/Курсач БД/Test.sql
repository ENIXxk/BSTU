USE TransportApp;
SELECT * FROM interaction.Notifications;
--==ТЕСТ==

--==ФУНКЦИИ==
PRINT '=== Тест функций ===';
SELECT dbo.fn_GetFullUserName(2) AS FullName;

SELECT dbo.fn_GetUserReviewCount(5) AS ReviewCount;

SELECT dbo.fn_UserActiveOffers(2) AS ActiveOffers;

SELECT dbo.fn_UserNotificationCount(2, 1) AS UnreadNotifications;

SELECT dbo.fn_SupplierLicenseDaysLeft(200009) AS DaysLeft;

SELECT dbo.fn_GetUserAvgRating(2) AS AvgRating;

SELECT dbo.fn_IsUserSupplier(200009) AS IsSupplier;

SELECT dbo.fn_GetUserRoleName(3) AS RoleName;

SELECT dbo.fn_TotalPaymentsByUser(2) AS TotalPayments;

SELECT dbo.fn_OpenedTickets(2) AS OpenedTickets;

SELECT dbo.fn_ActiveComplaintsAgainst(1) AS ActiveComplaints;

SELECT dbo.fn_CountReviewsForOffer(3) AS ReviewsForOffer_1;

SELECT dbo.fn_GetOfferAvgRating(3) AS OfferAvgRating_1;

SELECT dbo.fn_IsOfferActive(1) AS IsOffer1Active;

SELECT dbo.fn_DaysUntilOffer(1) AS DaysUntilOffer_1;

SELECT dbo.fn_DaysSinceLastLogin(4) AS DaysSinceLastLogin_1;

SELECT dbo.fn_CountResponsesForReview(3) AS ResponsesForReview_1;

SELECT dbo.fn_GetUserDialogCount(2) AS DialogCount_1;

SELECT dbo.fn_GetUnreadMessagesCount(5) AS UnreadMessages_1;

SELECT dbo.fn_GetPendingPaymentsCount(2) AS PendingPayments_1;

SELECT dbo.fn_GetUserLastActivity(2) AS Activity;
--==ПРОЦЕДУРЫ==
PRINT '=== Тест процедур ===';

EXEC prc_GetSupplierStats @UserID = 2;

EXEC prc_SendMessage
    @SenderID = 2,
    @ReceiverID = 5,
    @MesContent = N'Здравствуйте, есть ли свободный транспорт на завтра?',
    @MesAttachments = NULL;


EXEC prc_CreateComplaint 
    @ComUserID = 2, 
    @ComTargetID = 5, 
    @ComType = 'Нарушение', 
    @ComReason = 'Неверная информация', 
    @ComDescription = 'Указана ложная информация о перевозке';

EXEC prc_AddPayment 
    @PayTOffID = 1, 
    @PayUserID = 2, 
    @PayAmount = 1000.00, 
    @PayCurrency = 'RUB';

EXEC prc_GetDialogMessages @DialogID = 1;

EXEC prc_GetUserNotifications @UserID = 3;

EXEC prc_AddTransportOffer 
    @TOffUserID = 2,
    @TOffTitle = 'До Казани',
    @TOffDescription = 'Проезд через Минск',
    @TOffCurrency = 'BYN',
    @TOffDateTime = '2025-05-09 08:00',
    @VehicleType = 'Автобус',
    @Capacity = '2 т',
    @LicensePlate = 'A123BC77',
    @StartLocation = 'Брест',
    @EndLocation = 'Казань',
    @DriverName = 'Иванов И.И.';

EXEC prc_GetUserOffers @UserID = 2;

EXEC prc_GetReviewsForOffer @TOffID = 1;

EXEC prc_UpdateComplaintStatus 
    @ComID = 1, 
    @NewStatus = 'Resolved', 
    @ResolvedByID = 2;

EXEC prc_GetPlatformStats;

EXEC prc_GetUserPayments @UserID = 2;

EXEC prc_GetComplaintsAgainstUser @TargetUserID = 5;
go
EXEC prc_CreateSupportTicket 
    @SupTicketUserID = 2,
    @SupTicketSubject = 'Проблема с оплатой',
    @SupTicketDescription = 'Платеж не прошел, но деньги списаны',
    @SupTicketAttachments = NULL;
go
--select * from Support_tickets;
--select * from Complaints;
--select * from Users;
--select * from Roles;

EXEC prc_AddNewUser
    @UserSurname = 'Петров',
    @UserName = 'Сергей',
    @UserMiddleName = 'Иванович',
    @UserGender = 'M',
    @UserEmail = 'petrov@example.com',
    @UserPhoneNumber = '+375331234567',
    @UserPassword = 'password123',
    @RoleName = 'Supplier';

SELECT * from auth.Users;
--delete from auth.Users where UserSurname = 'Иванов';
--15
EXEC prc_BookTransport @UserID = 2, @TOffID = 1;
SELECT BookedByUsersID
FROM transport.Transport_offers
WHERE TOffID = 2;
--16
EXEC prc_CancelBooking @UserID = 4, @TOffID = 3;
--17
SELECT * from transport.Transport_offers;
EXEC prc_AddReview 
    @RevAdID = 3,
    @RevUserID = 5,
    @RevRating = 4,
    @RevComment = N'Очень удобный транспорт и вежливый водитель.';
--18
SELECT * from reviews.Reviews;
--19
EXEC prc_SearchTransportByTitle @Title = 'Тест';
--20
EXEC prc_DeleteReview @ReviewID = 2, @UserId = 5;
--21
EXEC prc_FilterAndSortTransport @StartLocation = 'Круглое';

select * from transport.Transport_offers;
--22
EXEC prc_UpdateTransportSchedule @TOffID = 1, @NewDateTime = '2025-10-06';
--23
EXEC prc_DeleteTransportOffer @TOffID = 2, @UserID = 2;
--24
EXEC prc_DeleteUserByID 100001;

EXEC CreateSupplier
    @UserSurname = N'Иванов',
    @UserName = N'Иван',
    @UserMiddleName = N'Иванович',
    @UserGender = 'M',
    @UserEmail = N'ivanovsup@example.com',
    @UserPhoneNumber = N'+79000000000',
    @UserPassword = N'strongpassword123',

    @SupCompanyName = N'ООО Транспорт',
    @SupLegalType = N'ООО',
    @SupTaxNumber = N'1234567890',
    @SupLicenseNumber = N'A123456',
    @SupLicenseExp = '2026-12-31',
    @SupAdress = N'г. Москва, ул. Примерная, д.1',
    @SupFleetSize = 10,
    @SupInsuranceInfo = N'Полис №123456',
    @SupDocuments = N'Скан лицензии и прочее',
    @SupContactPhone = N'+79001234567',
    @SupContactEmail = N'support@company.com',
    @SupEmergencyPhone = N'+37533423423';

EXEC prc_UpdatePaymentStatus @PayID = 23, @NewStatus = 'completed';

EXEC prc_AddResponseToReview
    @RtrReviewID = 3,
    @RtrUserID = 2,
    @RtrTitle = N'Благодарим за отзыв',
    @RtrDescription = N'Мы рады, что вам понравилось!',
    @RtrAttachments = NULL,
    @RtrIsPublic = 1;

EXEC prc_GetUserActivityReport;

--SELECT * FROM reviews.Reviews;
--SELECT * FROM transport.Transport_offers;
--==ТРИГГЕРЫ==
PRINT '=== Тест триггеров ===';

BEGIN TRANSACTION;

INSERT INTO auth.Roles (RoleName, RolePerms) VALUES ('TestRole', 'Тестовые права');
DECLARE @RoleID INT = SCOPE_IDENTITY();

INSERT INTO auth.Users (UserRoleID, UserSurname, UserName, UserEmail, UserPhoneNumber, UserPassword)
VALUES (@RoleID, 'Тестов', 'Тест', 'testuser@example.com', '1234567890', 'pass');
DECLARE @UserID INT = SCOPE_IDENTITY();

-- Триггер trg_AfterUserInsert
SELECT * FROM interaction.Notifications WHERE NoteUserID = @UserID;

-- Триггер trg_NewComplaintNotification
INSERT INTO interaction.Complaints (ComUserID, ComResolvedByID, ComTargetID, ComType, ComReason, ComDescription, ComStatus)
VALUES (@UserID, @UserID, 1, 'Тип', 'Причина', 'Описание', 'Ожидание');
SELECT * FROM interaction.Notifications WHERE NoteType = 'New Complaint Submitted';

-- Триггер trg_NewMessageNotification и trg_AfterMessageInsert
INSERT INTO interaction.Dialogs (DialogUser1ID, DialogLastMesTime) VALUES (@UserID, GETDATE());
DECLARE @DialogID INT = SCOPE_IDENTITY();
INSERT INTO interaction.Messages (MesDialogID, MesSenderID, MesReceiverID, MesContent) 
VALUES (@DialogID, @UserID, @UserID, 'Тестовое сообщение');
SELECT * FROM interaction.Messages WHERE MesReceiverID = @UserID;
SELECT * FROM interaction.Notifications WHERE NoteType = 'New Message';

-- Триггер trg_ReviewNotification
INSERT INTO transport.Transport_offers (TOffUserID, TOffTitle, TOffCurrency, TOffDateTime, VehicleType, Capacity, LicensePlate, StartLocation, EndLocation, DriverName)
VALUES (@UserID, 'Тестовое предложение', 'RUB', GETDATE(), 'Bus', '40', 'A123BC', 'Москва', 'Санкт-Петербург', 'Иванов');
DECLARE @TOffID INT = SCOPE_IDENTITY();
INSERT INTO reviews.Reviews (RevAdID, RevUserID, RevRating, RevComment)
VALUES (@TOffID, @UserID, 5, 'Отлично!');
SELECT * FROM interaction.Notifications WHERE NoteType = 'New Review';

-- Триггер trg_UpdateSupplierRatingAfterReview
INSERT INTO suppliers.Suppliers (SupUserID, SupCompanyName, SupLegalType, SupTaxNumber, SupLicenseNumber, SupLicenseExp, SupAdress, SupFleetSize, SupInsuranceInfo, SupRating, SupJoinedDate, SupDocuments, SupContactPhone, SupContactEmail, SupEmergencyPhone)
VALUES (@UserID, 'Test Company', 'ООО', '123456789', 'LIC-001', '2030-12-31', 'г. Москва', 10, 'Застрахован', 4.0, '2024-01-01', 'Документы', '89001234567', 'test@company.com', '89007654321');
SELECT SupRating FROM suppliers.Suppliers WHERE SupUserID = @UserID;

-- Триггер trg_ComplaintStatusChanged
UPDATE interaction.Complaints SET ComStatus = 'Resolved' WHERE ComUserID = @UserID;
SELECT * FROM interaction.Notifications WHERE NoteType LIKE 'Complaint Status Updated%';

-- Триггер trg_SupportTicketStatusChanged
INSERT INTO interaction.Support_tickets (SupTicketUserID, SupTicketSubject, SupTicketDescription, SupTicketStatus, SupWhoRespondedID)
VALUES (@UserID, 'Проблема', 'Описание проблемы', 'Open', @UserID);
DECLARE @TicketID INT = SCOPE_IDENTITY();
UPDATE interaction.Support_tickets SET SupTicketStatus = 'Resolved' WHERE SupTicketID = @TicketID;
SELECT * FROM interaction.Notifications WHERE NoteType LIKE 'Support Ticket Updated%';

-- Триггер trg_PaymentStatusChanged
INSERT INTO finance.Payments (PayTOffID, PayUserID, PayAmount, PayCurrency, PayStatus)
VALUES (@TOffID, @UserID, 1000.00, 'RUB', 'Pending');
DECLARE @PayID INT = SCOPE_IDENTITY();
UPDATE finance.Payments SET PayStatus = 'Completed' WHERE PayID = @PayID;
SELECT * FROM interaction.Notifications WHERE NoteType LIKE 'Payment Status Changed%';

-- Триггер trg_NewTransportOfferNotification
INSERT INTO transport.Transport_offers (TOffUserID, TOffTitle, TOffCurrency, TOffDateTime, VehicleType, Capacity, LicensePlate, StartLocation, EndLocation, DriverName)
VALUES (@UserID, 'Новое объявление', 'RUB', GETDATE(), 'Truck', '20', 'X987YZ', 'Казань', 'Уфа', 'Петров');
SELECT * FROM interaction.Notifications WHERE NoteType = 'New Transport Offer Submitted';

-- Триггер trg_DeleteNotificationsOnUserDelete и trg_PreventAdminDeletion
--select * from auth.Users where UserRoleID = 1;
--EXEC prc_DeleteUserByID 2;
EXEC prc_DeleteUserByID 99999;
SELECT * from interaction.Notifications;
ROLLBACK;
