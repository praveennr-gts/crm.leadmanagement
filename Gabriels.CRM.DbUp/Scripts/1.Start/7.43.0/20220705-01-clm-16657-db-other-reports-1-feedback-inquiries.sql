IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Feedback_Inquiries'
		)
BEGIN
	CREATE TABLE Feedback_Inquiries (
		[IdFeedbackInquiry] INT IDENTITY(1, 1)
		,[Name] NVARCHAR(500)
		,[Email] NVARCHAR(500)
		,[Phone] NVARCHAR(500)
		,[Rate the Site] NVARCHAR(500)
		,[Message] NVARCHAR(MAX)
		,[Visitor Type] NVARCHAR(500)
		,[DateCreated] DATETIME
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Feedback_RateSite'
		)
BEGIN
	CREATE TABLE Configuration_Feedback_RateSite (
		[Id] INT IDENTITY(1, 1)
		,[Rate the Site] NVARCHAR(500)
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Feedback_VisitorType'
		)
BEGIN
	CREATE TABLE Configuration_Feedback_VisitorType (
		[Id] INT IDENTITY(1, 1)
		,[Visitor Type] NVARCHAR(500)
		)
END
