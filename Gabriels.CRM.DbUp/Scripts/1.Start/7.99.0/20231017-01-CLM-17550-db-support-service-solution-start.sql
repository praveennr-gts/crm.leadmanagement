IF OBJECT_ID(N'Configuration_SupportService_ProductTypes', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_SupportService_ProductTypes (
		IdProductType INT IDENTITY(1, 1) NOT NULL
		,IdAppuser INT NOT NULL
		,Name VARCHAR(100) NOT NULL
		)
END
GO

IF OBJECT_ID(N'Configuration_SupportService_TicketTypes', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_SupportService_TicketTypes (
		IdTicketType INT IDENTITY(1, 1) NOT NULL
		,IdAppuser INT NOT NULL
		,Name VARCHAR(100) NOT NULL
		)
END
GO

IF OBJECT_ID(N'Configuration_SupportService_TicketStatusTypes', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_SupportService_TicketStatusTypes (
		IdTicketStatusType INT IDENTITY(0, 1) NOT NULL
		,IdAppUser INT NOT NULL
		,Name VARCHAR(100) NOT NULL
		)
END
GO

IF OBJECT_ID(N'Configuration_SupportService_TicketCostTypes', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_SupportService_TicketCostTypes (
		IdTicketCostType INT IDENTITY(0, 1) NOT NULL
		,IdAppUser INT NOT NULL
		,Name VARCHAR(100) NOT NULL
		)
END
GO

IF OBJECT_ID(N'Configuration_SupportService_TicketsManager', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_SupportService_TicketsManager (
		Id INT IDENTITY(1, 1) NOT NULL
		,IdAppUser INT NOT NULL
		,PerPage INT
		,SortColumn VARCHAR(100)
		,SortMode VARCHAR(100)
		)
END
GO

IF OBJECT_ID(N'SupportService_Ticket_Comments', N'U') IS NULL
BEGIN
	CREATE TABLE SupportService_Ticket_Comments (
		IdComment INT IDENTITY(1, 1) NOT NULL
		,IdTicket INT NOT NULL
		,Comment VARCHAR(MAX)
		,AttachedName VARCHAR(200)
		,AttachedUrl VARCHAR(500)
		,DateUpdated DATETIME
		,Author INT
		)
END
GO

IF OBJECT_ID(N'SupportService_Tickets', N'U') IS NULL
BEGIN
	CREATE TABLE SupportService_Tickets (
		IdTicket INT IDENTITY(1, 1) NOT NULL
		,IdAppUser INT
		,Title VARCHAR(200)
		,IdTicketType INT
		,IdTicketStatusType INT
		,IdTicketCostType INT
		,IdProductType INT
		,DateCreated DATETIME
		,DateApproved DATETIME
		,DateCompleted DATETIME
		,Amount MONEY
		,GTSAssignee INT
		)
END
GO
