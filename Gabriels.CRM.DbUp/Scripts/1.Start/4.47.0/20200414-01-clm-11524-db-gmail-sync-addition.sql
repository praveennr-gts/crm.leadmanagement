IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_GoogleSync'
			AND COLUMN_NAME = 'GmailLastSyncTimeStamp'
		)
BEGIN
	ALTER TABLE AppUser_GoogleSync ADD GmailLastSyncTimeStamp DATETIME
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_GoogleSync'
			AND COLUMN_NAME = 'GmailLastModifiedToken'
		)
BEGIN
	ALTER TABLE AppUser_GoogleSync ADD GmailLastModifiedToken VARCHAR(500)
END
GO

IF OBJECT_ID('GMailMessageLog') IS NULL
BEGIN
	CREATE TABLE GMailMessageLog (
		AuthenticationToken VARCHAR(500)
		,IdActivity INT
		,Subject VARCHAR(200)
		,Snippet VARCHAR(500)
		,MessageHTML NVARCHAR(MAX)
		,MessageText NVARCHAR(MAX)
		,IdMessage VARCHAR(150)
		,IdThread VARCHAR(150)
		,LabelIds VARCHAR(500)
		,HistoryId INT
		,DateCreated DATETIME
		,MessageFrom VARCHAR(200)
		,MessageTo VARCHAR(500)
		,Attachments NVARCHAR(MAX)
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'GmailMessageTVP'
		)
	CREATE TYPE [dbo].[GmailMessageTVP] AS TABLE (
		ContactEmail VARCHAR(200)
		,ContactName VARCHAR(200)
		,IdActivityType INT
		,Subject VARCHAR(200)
		,Snippet VARCHAR(500)
		,MessageHTML NVARCHAR(MAX)
		,MessageText NVARCHAR(MAX)
		,IdMessage VARCHAR(150)
		,IdThread VARCHAR(150)
		,LabelIds VARCHAR(500)
		,HistoryId INT
		,DateCreated DATETIME
		,MessageFrom VARCHAR(200)
		,MessageTo VARCHAR(500)
		,Attachments NVARCHAR(MAX)
		)
GO

