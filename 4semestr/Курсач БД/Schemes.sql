USE TransportApp;
GO
CREATE SCHEMA auth;   -- аутентификаци€ и роли
GO
CREATE SCHEMA transport;    -- объ€влени€ и документы
GO
CREATE SCHEMA reviews;      -- отзывы
GO
CREATE SCHEMA suppliers;    -- поставщики
GO
CREATE SCHEMA interaction;  -- диалоги, сообщени€, уведомлени€, тикеты, жалобы
GO
CREATE SCHEMA finance;      -- платежи

GO

-- auth
ALTER SCHEMA auth TRANSFER dbo.Roles;
ALTER SCHEMA auth TRANSFER dbo.Users;
-- transport
ALTER SCHEMA transport TRANSFER dbo.Transport_offers;
ALTER SCHEMA transport TRANSFER dbo.Vehicle_documents;
-- reviews
ALTER SCHEMA reviews TRANSFER dbo.Reviews;
ALTER SCHEMA reviews TRANSFER dbo.ResponsesToReviews;
-- suppliers
ALTER SCHEMA suppliers TRANSFER dbo.Suppliers;
-- interaction
ALTER SCHEMA interaction TRANSFER dbo.Dialogs;
ALTER SCHEMA interaction TRANSFER dbo.Messages;
ALTER SCHEMA interaction TRANSFER dbo.Notifications;
ALTER SCHEMA interaction TRANSFER dbo.Support_tickets;
ALTER SCHEMA interaction TRANSFER dbo.Complaints;
-- finance
ALTER SCHEMA finance TRANSFER dbo.Payments;
GO
