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
		
GO

GRANT SELECT ON Queue_Email_ListSIR TO crm;  
GO

GRANT DELETE ON Queue_Email_ListSIR TO crm;  
GO

GRANT INSERT ON Queue_Email_ListSIR TO crm;  
GO

GRANT UPDATE ON Queue_Email_ListSIR TO crm;  
GO
