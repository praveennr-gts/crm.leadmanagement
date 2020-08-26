IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Client_QueueEmail_Table
		WHERE IdWebsite = 0
			AND TableName = 'Queue_Email'
		)
	INSERT INTO Configuration_Client_QueueEmail_Table (
		IdWebsite
		,TableName
		)
	SELECT 0
		,'Queue_Email'
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Client_QueueEmail_Table
		WHERE IdWebsite = 561
			AND TableName = 'Queue_Email_GGSIR'
		)
	INSERT INTO Configuration_Client_QueueEmail_Table (
		IdWebsite
		,TableName
		)
	SELECT 561
		,'Queue_Email_GGSIR'