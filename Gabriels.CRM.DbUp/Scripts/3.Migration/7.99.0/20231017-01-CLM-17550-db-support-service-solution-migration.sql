IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SupportService_ProductTypes
		)
BEGIN
	INSERT INTO Configuration_SupportService_ProductTypes (
		IdAppUser
		,Name
		)
	VALUES (
		0
		,'Agent Website'
		)
		,(
		0
		,'Broker Website'
		)
		,(
		0
		,'Property Website'
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SupportService_TicketTypes
		)
BEGIN
	INSERT INTO Configuration_SupportService_TicketTypes (
		IdAppUser
		,Name
		)
	VALUES (
		0
		,'Custom'
		)
		,(
		0
		,'Question'
		)
		,(
		0
		,'Report Error'
		)
		,(
		0
		,'Service Request: $50 per Request'
		)
		,(
		0
		,'Suggestion'
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SupportService_TicketStatusTypes
		)
BEGIN
	INSERT INTO Configuration_SupportService_TicketStatusTypes (
		IdAppUser
		,Name
		)
	VALUES (
		0
		,'Open'
		)
		,(
		0
		,'In progress'
		)
		,(
		0
		,'Completed'
		)
		,(
		0
		,'Reopened'
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SupportService_TicketCostTypes
		)
BEGIN
	INSERT INTO Configuration_SupportService_TicketCostTypes (
		IdAppUser
		,Name
		)
	VALUES (
		0
		,'None'
		)
		,(
		0
		,'Estimating'
		)
		,(
		0
		,'Estimated'
		)
		,(
		0
		,'Approved'
		)
		,(
		0
		,'Declined'
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SupportService_TicketsManager
		)
BEGIN
	INSERT INTO Configuration_SupportService_TicketsManager (
		IdAppUser
		,PerPage
		,SortColumn
		,SortMode
		)
	VALUES (
		0
		,25
		,'CreationDate'
		,'DESC'
		)
END
GO

