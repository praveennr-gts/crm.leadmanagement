IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ActivityType_Questions'
		)
	CREATE TABLE ActivityType_Questions (
		IdActivityTypeQuestion INT IDENTITY(1, 1)
		,ActivityType INT
		,Question VARCHAR(MAX)
		,DateCreated DATETIME DEFAULT(GetDate())
		,[Enabled] BIT DEFAULT(1) CONSTRAINT FK_ActivityType_Questions_ActivityType FOREIGN KEY (ActivityType) REFERENCES ActivityType(ActivityType)
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ActivityType_Questions_Answers'
		)
	CREATE TABLE ActivityType_Questions_Answers (
		IdActivityTypeAnswer INT IDENTITY(1, 1)
		,IdActivityTypeQuestion INT
		,Answer VARCHAR(500)
		,IdLeadActivity INT
		,DateCreated DATETIME DEFAULT(GetDate())
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND NAME = 'ActivityTypeQuestionAnswerTVP'
		)
	CREATE TYPE [dbo].[ActivityTypeQuestionAnswerTVP] AS TABLE (
		[IdActivityTypeQuestion] INT
		,[Answer] VARCHAR(MAX)
		)