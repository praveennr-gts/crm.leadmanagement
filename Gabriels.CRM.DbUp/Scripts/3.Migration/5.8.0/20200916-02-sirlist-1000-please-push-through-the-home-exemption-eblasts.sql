IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Client_QueueEmail_Table
		WHERE IdWebsite = 479
		)
	INSERT INTO Configuration_Client_QueueEmail_Table (
		IdWebsite
		,TableName
		)
	SELECT 479
		,'Queue_Email_ListSIR'