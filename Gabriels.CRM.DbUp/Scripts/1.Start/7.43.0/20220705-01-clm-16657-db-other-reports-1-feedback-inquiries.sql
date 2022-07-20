IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact_FeedbackInquiries'
		)
BEGIN
	CREATE TABLE Contact_FeedbackInquiries (
		[IdFeedbackInquiry] INT IDENTITY(1, 1)
		,[IdContact] INT
		,[Rate The Site] NVARCHAR(500)
		,[Visitor Type] NVARCHAR(500)
		,[DateCreated] DATETIME
		)
END

