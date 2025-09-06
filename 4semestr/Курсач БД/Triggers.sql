USE TransportApp;

--===ТРИГГЕРЫ===
--DROP TRIGGER IF EXISTS auth.trg_AfterUserInsert;
--DROP TRIGGER IF EXISTS interaction.trg_AfterMessageInsert;
--DROP TRIGGER IF EXISTS suppliers.trg_ValidateSupplierRating;
--DROP TRIGGER IF EXISTS reviews.trg_ReviewNotification;
--DROP TRIGGER IF EXISTS interaction.trg_NewMessageNotification;
--DROP TRIGGER IF EXISTS interaction.trg_NewComplaintNotification;
--DROP TRIGGER IF EXISTS transport.trg_NewTransportOfferNotification;
--DROP TRIGGER IF EXISTS interaction.trg_ComplaintStatusChanged;
--DROP TRIGGER IF EXISTS interaction.trg_SupportTicketStatusChanged;
--DROP TRIGGER IF EXISTS finance.trg_PaymentStatusChanged;
--DROP TRIGGER IF EXISTS reviews.trg_UpdateSupplierRatingAfterReview;
--DROP TRIGGER IF EXISTS auth.trg_DeleteNotificationsOnUserDelete;
--DROP TRIGGER IF EXISTS auth.trg_PreventAdminDeletion;

-- Логирование создания нового пользователя
go
CREATE TRIGGER trg_AfterUserInsert
ON auth.Users
AFTER INSERT
AS
BEGIN
    INSERT INTO interaction.Notifications (NoteUserID, NoteType, NoteIsEnabled, NoteCreatedAt, NoteStatus)
    SELECT UserID, 'Welcome', 1, GETDATE(), 'unread' FROM INSERTED
END;

-- Автоматическая установка статуса "непрочитано" при новом сообщении
go
CREATE TRIGGER trg_AfterMessageInsert
ON interaction.Messages
AFTER INSERT
AS
BEGIN
    UPDATE interaction.Messages
    SET MesReading = 0
    WHERE MesID IN (SELECT MesID FROM INSERTED)
END;

-- Проверка рейтинга при добавлении поставщика
DROP TRIGGER suppliers.trg_ValidateSupplierRating;
GO
CREATE TRIGGER trg_ValidateSupplierRating
ON suppliers.Suppliers
AFTER INSERT, UPDATE
AS
BEGIN
    -- Если в новых/обновлённых строках рейтинг выходит за пределы 0–5, откатываем
    IF EXISTS (
        SELECT 1
        FROM inserted i
        WHERE i.SupRating < 0 OR i.SupRating > 5
    )
    BEGIN
        RAISERROR('Рейтинг должен быть от 0 до 5.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;



--Уведомление при создании отзыва
go
CREATE TRIGGER trg_ReviewNotification
ON reviews.Reviews
AFTER INSERT
AS
BEGIN
    INSERT INTO interaction.Notifications (NoteUserID, NoteType, NoteStatus)
    SELECT 
        T.TOffUserID,
        'New Review',
        'Unread'
    FROM INSERTED I
    JOIN transport.Transport_offers T ON I.RevAdID = T.TOffID
END;

--Уведомление при новом сообщении
go
CREATE TRIGGER trg_NewMessageNotification
ON interaction.Messages
AFTER INSERT
AS
BEGIN
    INSERT INTO interaction.Notifications (NoteUserID, NoteType, NoteStatus)
    SELECT 
        MesReceiverID,
        'New Message',
        'Unread'
    FROM INSERTED
END;

--Уведомление о жалобе
go
CREATE TRIGGER trg_NewComplaintNotification
ON interaction.Complaints
AFTER INSERT
AS
BEGIN
    DECLARE @AdminID INT

    SELECT TOP 1 @AdminID = UserID
    FROM auth.Users
    WHERE UserRoleID IN (SELECT RoleID FROM auth.Roles WHERE RoleName = 'Admin')

    IF @AdminID IS NOT NULL
    BEGIN
        INSERT INTO interaction.Notifications (NoteUserID, NoteType, NoteStatus)
        VALUES (@AdminID, 'New Complaint Submitted', 'Unread')
    END
END;


--Уведомлении о новом объявлении
go
CREATE TRIGGER trg_NewTransportOfferNotification
ON transport.Transport_offers
AFTER INSERT
AS
BEGIN
    DECLARE @AdminID INT

    SELECT TOP 1 @AdminID = UserID
    FROM auth.Users
    WHERE UserRoleID IN (SELECT RoleID FROM auth.Roles WHERE RoleName = 'Admin')

    IF @AdminID IS NOT NULL
    BEGIN
        INSERT INTO interaction.Notifications (NoteUserID, NoteType, NoteStatus)
        VALUES (@AdminID, 'New Transport Offer Submitted', 'Unread')
    END
END;

--Уведомление об изменении статуса жалобы
go
CREATE TRIGGER trg_ComplaintStatusChanged
ON interaction.Complaints
AFTER UPDATE
AS
BEGIN
    INSERT INTO interaction.Notifications (NoteUserID, NoteType, NoteStatus)
    SELECT 
        i.ComUserID,
        'Complaint Status Updated: ' + i.ComStatus, 
		'updated'
    FROM INSERTED i
    JOIN DELETED d ON i.ComID = d.ComID
    WHERE ISNULL(i.ComStatus, '') <> ISNULL(d.ComStatus, '')
END;

--Уведомление об изменении статуса обращения в тп
go
CREATE TRIGGER trg_SupportTicketStatusChanged
ON interaction.Support_tickets
AFTER UPDATE
AS
BEGIN
    INSERT INTO interaction.Notifications (NoteUserID, NoteType, NoteStatus)
    SELECT 
        i.SupTicketUserID,
        'Support Ticket Updated: ' + i.SupTicketStatus,
		'updated'
    FROM INSERTED i
    JOIN DELETED d ON i.SupTicketID = d.SupTicketID
    WHERE ISNULL(i.SupTicketStatus, '') <> ISNULL(d.SupTicketStatus, '')
END;

--Уведомление при смене статуса платежа
go
CREATE TRIGGER trg_PaymentStatusChanged
ON finance.Payments
AFTER UPDATE
AS
BEGIN
    INSERT INTO interaction.Notifications (NoteUserID, NoteType, NoteStatus)
    SELECT 
        i.PayUserID,
        'Payment Status Changed: ' + i.PayStatus,
		'updated'
    FROM INSERTED i
    JOIN DELETED d ON i.PayID = d.PayID
    WHERE ISNULL(i.PayStatus, '') <> ISNULL(d.PayStatus, '')
END;

--Автоматическое обновление рейтинга
GO
CREATE TRIGGER trg_UpdateSupplierRatingAfterReview
ON reviews.Reviews
AFTER INSERT
AS
BEGIN
    UPDATE S
    SET SupRating = (
        SELECT AVG(CAST(R.RevRating AS FLOAT))
        FROM transport.Transport_offers T
        JOIN Reviews R ON T.TOffID = R.RevAdID
        WHERE T.TOffUserID = S.SupUserID
    )
    FROM suppliers.Suppliers S
    WHERE S.SupUserID IN (
        SELECT T.TOffUserID
        FROM INSERTED I
        JOIN transport.Transport_offers T ON I.RevAdID = T.TOffID
    )
END;
--Удаление/бан пользователя => удаление уведомлений для него
GO
CREATE TRIGGER trg_DeleteNotificationsOnUserDelete
ON auth.Users
AFTER DELETE
AS
BEGIN
    DELETE FROM interaction.Notifications
    WHERE NoteUserID IN (SELECT UserID FROM DELETED)
END;
--Админа не удалить
GO
CREATE TRIGGER trg_PreventAdminDeletion
ON auth.Users
INSTEAD OF DELETE
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM DELETED D
        JOIN Roles R ON D.UserRoleID = R.RoleID
        WHERE R.RoleName = 'Admin'
    )
    BEGIN
        RAISERROR('Удаление администратора запрещено.', 16, 1);
        RETURN;
    END

    DELETE FROM Users WHERE UserID IN (SELECT UserID FROM DELETED)
END;

--==ПРОВЕРКА==
--INSERT INTO auth.Users (UserRoleID, UserSurname, UserName, UserEmail, UserPhoneNumber, UserGender, UserPassword)
--VALUES (2, 'Иванов', 'Иван', 'ivan@mail.com', '+375333333333', 'M', '123456');

--INSERT INTO interaction.Messages (MesDialogID, MesSenderID, MesReceiverID, MesContent, MesSentAt)
--VALUES (1, 2, 3, 'Привет!', GETDATE());

--INSERT INTO suppliers.Suppliers (SupUserID, SupCompanyName, SupRating)
--VALUES (1, 'ООО Ромашка', 6); -- ошибка

--INSERT INTO reviews.Reviews (RevUserID, RevAdID, RevRating, RevComment)
--VALUES (3, 1, 5, 'Отличный перевозчик!');

--INSERT INTO interaction.Complaints (ComUserID, ComTargetID, ComType, ComReason, ComDescription, ComStatus)
--VALUES (2, 3, 'Нарушение', 'Грубость', 'Пользователь грубил', 'Ожидает рассмотрения');

--INSERT INTO transport.Transport_offers (
--    TOffUserID, TOffTitle, TOffDescription, TOffCurrency,
--    TOffDateTime, VehicleType, Capacity, LicensePlate,
--    StartLocation, EndLocation, DriverName
--) VALUES (
--    2, 'Переезд в СПб', 'Груз до 2 тонн', 'RUB',
--    GETDATE(), 'Газель', '2 т', 'А001ВС77',
--    'Москва', 'Санкт-Петербург', 'Смирнов А.А.'
--);

--UPDATE interaction.Complaints SET ComStatus = 'Решена' WHERE ComID = 1;

--UPDATE interaction.Support_tickets SET SupTicketStatus = 'Закрыт' WHERE SupTicketID = 1;

--UPDATE finance.Payments SET PayStatus = 'Подтвержден' WHERE PayID = 1;

--DELETE FROM auth.Users WHERE UserID = 2;--АДМИН
--SELECT * from auth.Users;

--DELETE FROM auth.Users WHERE UserID = 5;--НЕ АДМИН

