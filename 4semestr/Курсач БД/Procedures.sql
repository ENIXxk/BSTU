USE TransportApp;

--===ПРОЦЕДУРЫ===

--1. Статистика поставщика
go
CREATE PROCEDURE prc_GetSupplierStats
    @UserID INT
AS
BEGIN
    SELECT 
        COUNT(DISTINCT T.TOffID) AS TotalOffers,
        AVG(R.RevRating) AS AvgRating,
        COUNT(R.RevID) AS TotalReviews
    FROM suppliers.Suppliers S
    LEFT JOIN transport.Transport_offers T ON S.SupUserID = T.TOffUserID
    LEFT JOIN reviews.Reviews R ON T.TOffID = R.RevAdID
    WHERE S.SupUserID = @UserID
END;


--2. Создание жалобы
go
CREATE PROCEDURE prc_CreateComplaint
    @ComUserID INT,
    @ComTargetID INT,
    @ComType NVARCHAR(50),
    @ComReason NVARCHAR(MAX),
    @ComDescription NVARCHAR(MAX)
AS
BEGIN
INSERT INTO interaction.Complaints (
    ComUserID, ComTargetID, ComType, ComReason, ComDescription, ComStatus, ComCreatedAt
)
VALUES (
    @ComUserID, @ComTargetID, @ComType, @ComReason, @ComDescription, 'Ожидает рассмотрения', GETDATE()
)
END;

--3. Добавление платежа
go
CREATE PROCEDURE prc_AddPayment
    @PayTOffID INT,
    @PayUserID INT,
    @PayAmount DECIMAL(10, 2),
    @PayCurrency NVARCHAR(10)
AS
BEGIN
    INSERT INTO finance.Payments (
        PayTOffID, PayUserID, PayAmount, PayCurrency, PayStatus
    )
    VALUES (
        @PayTOffID, @PayUserID, @PayAmount, @PayCurrency, 'Pending'
    )
END;



--4. Получение всех сообщений диалога
go
CREATE PROCEDURE prc_GetDialogMessages
    @DialogID INT
AS
BEGIN
    SELECT * 
    FROM interaction.Messages
    WHERE MesDialogID = @DialogID
    ORDER BY MesSentAt ASC
END;

--5. Получений всех уведомлений пользователя
go
CREATE PROCEDURE prc_GetUserNotifications
    @UserID INT
AS
BEGIN
    SELECT * 
    FROM interaction.Notifications
    WHERE NoteUserID = @UserID
    ORDER BY NoteCreatedAt DESC
END;

--6. Добавление объявления
go
CREATE PROCEDURE prc_AddTransportOffer
    @TOffUserID INT,
    @TOffTitle NVARCHAR(255),
    @TOffDescription NVARCHAR(MAX),
    @TOffCurrency NVARCHAR(10),
    @TOffDateTime DATETIME,
    @VehicleType NVARCHAR(100),
    @Capacity NVARCHAR(50),
    @LicensePlate NVARCHAR(50),
    @StartLocation NVARCHAR(255),
    @EndLocation NVARCHAR(255),
    @DriverName NVARCHAR(100)
AS
BEGIN
    INSERT INTO transport.Transport_offers (
        TOffUserID, TOffTitle, TOffDescription, TOffCurrency,
        TOffDateTime, VehicleType, Capacity, LicensePlate,
        StartLocation, EndLocation, DriverName
    )
    VALUES (
        @TOffUserID, @TOffTitle, @TOffDescription, @TOffCurrency,
        @TOffDateTime, @VehicleType, @Capacity, @LicensePlate,
        @StartLocation, @EndLocation, @DriverName
    )
END;

--7. Получение объявлений
go
CREATE PROCEDURE prc_GetUserOffers
    @UserID INT
AS
BEGIN
    SELECT * 
    FROM transport.Transport_offers
    WHERE TOffUserID = @UserID
    ORDER BY TOffCreatedAt DESC
END;

--8. Добавление нового пользователя
go
CREATE PROCEDURE prc_AddNewUser
    @UserSurname NVARCHAR(100),
    @UserName NVARCHAR(100),
    @UserMiddleName NVARCHAR(100) = NULL,
    @UserGender CHAR(1),
    @UserEmail NVARCHAR(255),
    @UserPhoneNumber NVARCHAR(20) = NULL,
    @UserPassword NVARCHAR(MAX),
    @RoleName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @RoleID INT;
        SELECT @RoleID = RoleID 
        FROM auth.Roles 
        WHERE RoleName = @RoleName;

        IF @RoleID IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, 'Указанная роль не существует', 1;
        END

        IF EXISTS (SELECT 1 FROM auth.Users WHERE UserEmail = @UserEmail)
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50001, 'Пользователь с таким email уже существует', 1;
        END

        INSERT INTO auth.Users (
            UserRoleID, UserSurname, UserName, UserMiddleName,
            UserGender, UserEmail, UserPhoneNumber, UserPassword
        )
        VALUES (
            @RoleID, @UserSurname, @UserName, @UserMiddleName,
            @UserGender, @UserEmail, @UserPhoneNumber, @UserPassword
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END;

go

--9. Получение отзывов на объявление
CREATE PROCEDURE prc_GetReviewsForOffer
    @TOffID INT
AS
BEGIN
    SELECT * FROM reviews.Reviews WHERE RevAdID = @TOffID
END;

--10. Обновление статуса жалобы	
go
CREATE PROCEDURE prc_UpdateComplaintStatus
    @ComID INT,
    @NewStatus NVARCHAR(50),
    @ResolvedByID INT
AS
BEGIN
    UPDATE interaction.Complaints
    SET ComStatus = @NewStatus,
        ComResolvedAt = GETDATE(),
        ComResolvedByID = @ResolvedByID
    WHERE ComID = @ComID
END;
go
ALTER PROCEDURE prc_UpdateComplaintStatus
    @ComID INT,
    @NewStatus NVARCHAR(50),
    @ResolvedByID INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE UserID = @ResolvedByID)
    BEGIN
        THROW 50002, 'Пользователь, закрывающий жалобу, не существует', 1;
    END;

    UPDATE interaction.Complaints
    SET 
        ComStatus = @NewStatus,
        ComResolvedAt = GETDATE(),
        ComResolvedByID = @ResolvedByID
    WHERE ComID = @ComID
END;

--11. Статистика
GO
CREATE PROCEDURE prc_GetPlatformStats
AS
BEGIN
    SELECT 
        (SELECT COUNT(*) FROM auth.Users) AS TotalUsers,
        (SELECT COUNT(*) FROM transport.Transport_offers) AS TotalOffers,
        (SELECT COUNT(*) FROM finance.Payments) AS TotalPayments,
        (SELECT COUNT(*) FROM interaction.Complaints WHERE ComStatus NOT IN ('Resolved', 'Closed')) AS ActiveComplaints
END;
--12. История платежей
GO
CREATE PROCEDURE prc_GetUserPayments
    @UserID INT
AS
BEGIN
    SELECT 
        P.PayID,
        P.PayAmount,
        P.PayCurrency,
        P.PayStatus,
        P.PayData,
        T.TOffTitle
    FROM finance.Payments P
    INNER JOIN transport.Transport_offers T ON P.PayTOffID = T.TOffID
    WHERE P.PayUserID = @UserID
    ORDER BY P.PayData DESC
END;
--13. Все жалобы на пользователя
GO
CREATE PROCEDURE prc_GetComplaintsAgainstUser
    @TargetUserID INT
AS
BEGIN
    SELECT 
        ComID,
        ComType,
        ComReason,
        ComStatus,
        ComCreatedAt
    FROM interaction.Complaints
    WHERE ComTargetID = @TargetUserID
    ORDER BY ComCreatedAt DESC
END;
--14. Создание тикета
GO
CREATE PROCEDURE prc_CreateSupportTicket
    @SupTicketUserID INT,
    @SupTicketSubject NVARCHAR(255),
    @SupTicketDescription NVARCHAR(MAX),
    @SupTicketAttachments NVARCHAR(MAX)
AS
BEGIN
    INSERT INTO interaction.Support_tickets (
        SupTicketUserID, SupTicketSubject, SupTicketDescription,
        SupTicketAttachments, SupTicketStatus, SupTicketCreatedAt
    )
    VALUES (
        @SupTicketUserID, @SupTicketSubject, @SupTicketDescription,
        @SupTicketAttachments, 'Открыт', GETDATE()
    )
END;
--15. Поиск по названию
GO
CREATE PROCEDURE prc_SearchTransportByTitle
    @Title NVARCHAR(255)
AS
BEGIN
    SELECT *
    FROM transport.Transport_offers
    WHERE TOffTitle LIKE '%' + @Title + '%';
END;


--16. Бронирование
GO 
CREATE PROCEDURE prc_BookTransport
    @UserID INT,
    @TOffID INT
AS
BEGIN
    DECLARE @CurrentIDs NVARCHAR(MAX);

    SELECT @CurrentIDs = BookedByUsersID FROM transport.Transport_offers WHERE TOffID = @TOffID;

    IF CHARINDEX(',' + CAST(@UserID AS NVARCHAR) + ',', ',' + ISNULL(@CurrentIDs, '') + ',') = 0
    BEGIN
        IF @CurrentIDs IS NULL OR @CurrentIDs = ''
            SET @CurrentIDs = CAST(@UserID AS NVARCHAR);
        ELSE
            SET @CurrentIDs = @CurrentIDs + ',' + CAST(@UserID AS NVARCHAR);

        UPDATE transport.Transport_offers
        SET BookedByUsersID = @CurrentIDs
        WHERE TOffID = @TOffID;
    END
END;
 --17. Отменить бронь
GO
CREATE PROCEDURE prc_CancelBooking
    @UserID INT,
    @TOffID INT
AS
BEGIN
    DECLARE @CurrentIDs NVARCHAR(MAX);
    DECLARE @UpdatedIDs NVARCHAR(MAX);

    SELECT @CurrentIDs = BookedByUsersID FROM transport.Transport_offers WHERE TOffID = @TOffID;

    IF @CurrentIDs IS NOT NULL
    BEGIN
        ;WITH SplitIDs AS (
            SELECT value FROM STRING_SPLIT(@CurrentIDs, ',')
        )
        SELECT @UpdatedIDs = STRING_AGG(value, ',')
        FROM SplitIDs
        WHERE TRY_CAST(value AS INT) IS NOT NULL AND value <> CAST(@UserID AS NVARCHAR);

        UPDATE transport.Transport_offers
        SET BookedByUsersID = @UpdatedIDs
        WHERE TOffID = @TOffID;
    END
END;
--18. Удаление отзыва
GO
CREATE PROCEDURE prc_DeleteReview
    @ReviewID INT,
    @UserID INT
AS
BEGIN
    DELETE FROM reviews.Reviews
    WHERE RevID = @ReviewID AND RevUserID = @UserID;
END;

--19. Удаление транспортной услуги
GO
CREATE PROCEDURE prc_DeleteTransportOffer
    @TOffID INT,
    @UserID INT
AS
BEGIN
    DELETE FROM transport.Transport_offers
    WHERE TOffID = @TOffID AND TOffUserID = @UserID;
END;

--20. Изменение статус услуги
GO
CREATE PROCEDURE prc_SetTransportStatus
    @TOffID INT,
    @IsActive BIT
AS
BEGIN
    UPDATE transport.Transport_offers
    SET TOffIsActive = @IsActive
    WHERE TOffID = @TOffID;
END;
--21. Управление датой отправления 
GO
CREATE PROCEDURE prc_UpdateTransportSchedule
    @TOffID INT,
    @NewDateTime DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM transport.Transport_offers WHERE TOffID = @TOffID)
    BEGIN
        RAISERROR('Транспортное предложение с указанным ID не найдено.', 16, 1);
        RETURN;
    END

    UPDATE transport.Transport_offers
    SET TOffDateTime = @NewDateTime
    WHERE TOffID = @TOffID;

    PRINT 'Расписание обновлено успешно.';
END;

--22. Фильтрация
GO
CREATE PROCEDURE prc_FilterAndSortTransport
    @StartLocation NVARCHAR(255) = NULL,
    @EndLocation NVARCHAR(255) = NULL,
    @VehicleType NVARCHAR(100) = NULL,
    @SortBy NVARCHAR(50) = 'TOffCreatedAt',
    @SortOrder NVARCHAR(4) = 'DESC'
AS
BEGIN
    DECLARE @sql NVARCHAR(MAX) = '
    SELECT * FROM transport.Transport_offers
    WHERE 1=1 ';

    IF @StartLocation IS NOT NULL
        SET @sql += ' AND StartLocation = @StartLocation';
    IF @EndLocation IS NOT NULL
        SET @sql += ' AND EndLocation = @EndLocation';
    IF @VehicleType IS NOT NULL
        SET @sql += ' AND VehicleType = @VehicleType';

    SET @sql += ' ORDER BY ' + QUOTENAME(@SortBy) + ' ' + @SortOrder;

    EXEC sp_executesql @sql,
        N'@StartLocation NVARCHAR(255), @EndLocation NVARCHAR(255), @VehicleType NVARCHAR(100)',
        @StartLocation, @EndLocation, @VehicleType;
END;


--23. Создание отзыва 
GO
CREATE PROCEDURE prc_AddReview
    @RevAdID INT,
    @RevUserID INT,
    @RevRating INT,
    @RevComment NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM transport.Transport_offers WHERE TOffID = @RevAdID)
    BEGIN
        RAISERROR('Транспортная услуга с указанным ID не найдена.', 16, 1);
        RETURN;
    END
    IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE UserID = @RevUserID)
    BEGIN
        RAISERROR('Пользователь с указанным ID не найден.', 16, 1);
        RETURN;
    END
    IF @RevRating < 1 OR @RevRating > 5
    BEGIN
        RAISERROR('Оценка должна быть от 1 до 5.', 16, 1);
        RETURN;
    END
    INSERT INTO reviews.Reviews (RevAdID, RevUserID, RevRating, RevComment, RevCreatedAt)
    VALUES (@RevAdID, @RevUserID, @RevRating, @RevComment, GETDATE());

    PRINT 'Отзыв успешно добавлен.';
END;
--24. Удаление пользователя
GO
CREATE PROCEDURE prc_DeleteUserByID
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM reviews.ResponsesToReviews WHERE RtrUserID = @UserID;
        DELETE FROM reviews.Reviews WHERE RevUserID = @UserID;
        DELETE FROM interaction.Messages WHERE MesSenderID = @UserID OR MesReceiverID = @UserID;
        DELETE FROM interaction.Dialogs WHERE DialogUser1ID = @UserID;
        DELETE FROM finance.Payments WHERE PayUserID = @UserID;
        DELETE FROM interaction.Notifications WHERE NoteUserID = @UserID;
        DELETE FROM interaction.Support_tickets WHERE SupTicketUserID = @UserID OR SupWhoRespondedID = @UserID;
        DELETE FROM interaction.Complaints WHERE ComUserID = @UserID OR ComResolvedByID = @UserID;
        DELETE FROM transport.Vehicle_documents WHERE VehicleID IN (
            SELECT TOffID FROM transport.Transport_offers WHERE TOffUserID = @UserID
        );
		DELETE FROM reviews.ResponsesToReviews
		WHERE RtrReviewID IN (
			SELECT RevID FROM reviews.Reviews
			WHERE RevAdID IN (SELECT TOffID FROM transport.Transport_offers WHERE TOffUserID = @UserID)
		);
		DELETE FROM reviews.Reviews
		WHERE RevAdID IN (
			SELECT TOffID FROM transport.Transport_offers WHERE TOffUserID = @UserID
		);
        DELETE FROM transport.Transport_offers WHERE TOffUserID = @UserID;
        DELETE FROM suppliers.Suppliers WHERE SupUserID = @UserID;

        DELETE FROM auth.Users WHERE UserID = @UserID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        DECLARE @ErrMsg NVARCHAR(4000), @ErrSeverity INT;
        SELECT @ErrMsg = ERROR_MESSAGE(), @ErrSeverity = ERROR_SEVERITY();
        RAISERROR(@ErrMsg, @ErrSeverity, 1);
    END CATCH
END;
--25. Добавление поставщика
GO
CREATE PROCEDURE CreateSupplier
    @UserSurname NVARCHAR(100),
    @UserName NVARCHAR(100),
    @UserMiddleName NVARCHAR(100),
    @UserGender CHAR(1),
    @UserEmail NVARCHAR(255),
    @UserPhoneNumber NVARCHAR(20),
    @UserPassword NVARCHAR(MAX),
    
    @SupCompanyName NVARCHAR(255),
    @SupLegalType NVARCHAR(50),
    @SupTaxNumber NVARCHAR(20),
    @SupLicenseNumber NVARCHAR(50),
    @SupLicenseExp DATE,
    @SupAdress NVARCHAR(MAX),
    @SupFleetSize INT,
    @SupInsuranceInfo NVARCHAR(MAX),
    @SupDocuments NVARCHAR(MAX),
    @SupContactPhone NVARCHAR(20),
    @SupContactEmail NVARCHAR(255),
    @SupEmergencyPhone NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @UserID INT;
        DECLARE @SupplierRoleID INT;
        SELECT @SupplierRoleID = RoleID FROM auth.Roles WHERE RoleName = 'Supplier';

        IF @SupplierRoleID IS NULL
        BEGIN
            RAISERROR('Роль "Supplier" не найдена.', 16, 1);
            RETURN;
        END
        INSERT INTO auth.Users (
            UserRoleID, UserSurname, UserName, UserMiddleName,
            UserGender, UserEmail, UserPhoneNumber, UserPassword
        )
        VALUES (
            @SupplierRoleID, @UserSurname, @UserName, @UserMiddleName,
            @UserGender, @UserEmail, @UserPhoneNumber, @UserPassword
        );

        SET @UserID = SCOPE_IDENTITY();
        INSERT INTO suppliers.Suppliers (
            SupUserID, SupCompanyName, SupLegalType, SupTaxNumber, SupLicenseNumber,
            SupLicenseExp, SupAdress, SupFleetSize, SupInsuranceInfo,
            SupDocuments, SupContactPhone, SupContactEmail, SupEmergencyPhone, SupJoinedDate
        )
        VALUES (
            @UserID, @SupCompanyName, @SupLegalType, @SupTaxNumber, @SupLicenseNumber,
            @SupLicenseExp, @SupAdress, @SupFleetSize, @SupInsuranceInfo,
            @SupDocuments, @SupContactPhone, @SupContactEmail, @SupEmergencyPhone, GETDATE()
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        DECLARE @ErrMsg NVARCHAR(4000), @ErrSeverity INT;
        SELECT @ErrMsg = ERROR_MESSAGE(), @ErrSeverity = ERROR_SEVERITY();
        RAISERROR(@ErrMsg, @ErrSeverity, 1);
    END CATCH
END;
--26. Обновление статуса платежа
GO
CREATE PROCEDURE prc_UpdatePaymentStatus
    @PayID INT,
    @NewStatus NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM finance.Payments WHERE PayID = @PayID)
        BEGIN
            RAISERROR('Платёж с указанным PayID не найден.', 16, 1);
            RETURN;
        END

        UPDATE finance.Payments
        SET PayStatus = @NewStatus
        WHERE PayID = @PayID;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000), @ErrSeverity INT;
        SELECT @ErrMsg = ERROR_MESSAGE(), @ErrSeverity = ERROR_SEVERITY();
        RAISERROR(@ErrMsg, @ErrSeverity, 1);
    END CATCH
END;
--27. Добавление ответа на отзыв
GO
CREATE PROCEDURE prc_AddResponseToReview
    @RtrReviewID INT,
    @RtrUserID INT,
    @RtrTitle NVARCHAR(255),
    @RtrDescription NVARCHAR(MAX),
    @RtrAttachments NVARCHAR(MAX) = NULL,
    @RtrIsPublic BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM reviews.Reviews WHERE RevID = @RtrReviewID)
        BEGIN
            RAISERROR('Отзыв с указанным ID не найден.', 16, 1);
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE UserID = @RtrUserID)
        BEGIN
            RAISERROR('Пользователь с указанным ID не найден.', 16, 1);
            RETURN;
        END

        INSERT INTO reviews.ResponsesToReviews (
            RtrReviewID,
            RtrUserID,
            RtrTitle,
            RtrDescription,
            RtrAttachments,
            RtrCreatedAt,
            RtrIsPublic
        )
        VALUES (
            @RtrReviewID,
            @RtrUserID,
            @RtrTitle,
            @RtrDescription,
            @RtrAttachments,
            GETDATE(),
            @RtrIsPublic
        );
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000), @ErrSeverity INT;
        SELECT @ErrMsg = ERROR_MESSAGE(), @ErrSeverity = ERROR_SEVERITY();
        RAISERROR(@ErrMsg, @ErrSeverity, 1);
    END CATCH
END;
--28. Отправка сообщения
GO
CREATE PROCEDURE prc_SendMessage
    @SenderID INT,
    @ReceiverID INT,
    @MesContent NVARCHAR(MAX),
    @MesAttachments NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @DialogID INT;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE UserID = @SenderID)
        BEGIN
            RAISERROR('Отправитель не найден.', 16, 1);
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE UserID = @ReceiverID)
        BEGIN
            RAISERROR('Получатель не найден.', 16, 1);
            RETURN;
        END

        SELECT TOP 1 @DialogID = DialogID
        FROM interaction.Dialogs
        WHERE 
            (DialogUser1ID = @SenderID AND EXISTS (
                SELECT 1 FROM interaction.Messages WHERE MesDialogID = DialogID AND MesReceiverID = @ReceiverID))
            OR
            (DialogUser1ID = @ReceiverID AND EXISTS (
                SELECT 1 FROM interaction.Messages WHERE MesDialogID = DialogID AND MesReceiverID = @SenderID));

        IF @DialogID IS NULL
        BEGIN
            INSERT INTO interaction.Dialogs (DialogUser1ID, DialogLastMesTime)
            VALUES (@SenderID, GETDATE());

            SET @DialogID = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            UPDATE interaction.Dialogs
            SET DialogLastMesTime = GETDATE()
            WHERE DialogID = @DialogID;
        END

        INSERT INTO interaction.Messages (
            MesDialogID,
            MesSenderID,
            MesReceiverID,
            MesContent,
            MesAttachments,
            MesSentAt,
            MesReading
        )
        VALUES (
            @DialogID,
            @SenderID,
            @ReceiverID,
            @MesContent,
            @MesAttachments,
            GETDATE(),
            0
        );
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000), @ErrSeverity INT;
        SELECT @ErrMsg = ERROR_MESSAGE(), @ErrSeverity = ERROR_SEVERITY();
        RAISERROR(@ErrMsg, @ErrSeverity, 1);
    END CATCH
END;
--29. Получение отчета об активности пользователей
GO
CREATE PROCEDURE prc_GetUserActivityReport
AS
BEGIN
    SELECT 
        u.UserID,
        u.UserSurname + ' ' + u.UserName AS FullName,
        dbo.fn_DaysSinceLastLogin(u.UserID) AS DaysSinceLastLogin,
        dbo.fn_UserActiveOffers(u.UserID) AS ActiveOffers,
        dbo.fn_GetUserDialogCount(u.UserID) AS Dialogs,
        dbo.fn_GetUnreadMessagesCount(u.UserID) AS UnreadMessages,
        dbo.fn_GetUserReviewCount(u.UserID) AS ReviewCount,
        dbo.fn_TotalPaymentsByUser(u.UserID) AS TotalPayments
    FROM auth.Users u
    ORDER BY DaysSinceLastLogin DESC;
END;


--==ИСПОЛНЕНИЕ==
--1
EXEC prc_GetSupplierStats @UserID = 1;
--2
EXEC prc_CreateComplaint 
    @ComUserID = 2, 
    @ComTargetID = 5, 
    @ComType = 'Нарушение', 
    @ComReason = 'Неверная информация', 
    @ComDescription = 'Указана ложная информация о перевозке';
--3
EXEC prc_AddPayment 
    @PayTOffID = 1, 
    @PayUserID = 2, 
    @PayAmount = 1000.00, 
    @PayCurrency = 'RUB';
--4
EXEC prc_GetDialogMessages @DialogID = 1;
--5
EXEC prc_GetUserNotifications @UserID = 3;
--6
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
--7
EXEC prc_GetUserOffers @UserID = 2;
--8
EXEC prc_GetReviewsForOffer @TOffID = 1;
--9
EXEC prc_UpdateComplaintStatus 
    @ComID = 1, 
    @NewStatus = 'Resolved', 
    @ResolvedByID = 2;
--10
EXEC prc_GetPlatformStats;
--11
EXEC prc_GetUserPayments @UserID = 2;
--12
EXEC prc_GetComplaintsAgainstUser @TargetUserID = 5;
--13
EXEC prc_CreateSupportTicket 
    @SupTicketUserID = 2,
    @SupTicketSubject = 'Проблема с оплатой',
    @SupTicketDescription = 'Платеж не прошел, но деньги списаны',
    @SupTicketAttachments = NULL;

--select * from Support_tickets;
--select * from Complaints;
--select * from Users;
--select * from Roles;
--14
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
EXEC prc_BookTransport @UserID = 2, @TOffID = 2;
SELECT BookedByUsersID
FROM transport.Transport_offers
WHERE TOffID = 2;
--16
EXEC prc_CancelBooking @UserID = 2, @TOffID = 2;
--17
EXEC prc_AddReview 
    @RevAdID = 2,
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
