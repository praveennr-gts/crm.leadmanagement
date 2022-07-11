IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact_FeedbackInquiries'
		)
BEGIN
	CREATE TABLE Contact_FeedbackInquiries (
		[IdFeedbackInquiry] INT IDENTITY(1, 1)
		,[IdContact] INT
		,[Rate the Site] NVARCHAR(500)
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
