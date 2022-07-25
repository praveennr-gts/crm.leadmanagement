SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetFeedbackInquiries] @IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@SearchTerm NVARCHAR(100) = NULL
	,@RatetheSite NVARCHAR(500) = NULL
	,@Message NVARCHAR(MAX) = NULL
	,@VisitorType INT = 0
AS
BEGIN
	DECLARE @Feedback_Idleadtype INT

	SET @Feedback_Idleadtype = (
			SELECT IdLeadType
			FROM Configuration_LeadTypes
			WHERE [Key] = 'feedback-inquiries'
			)

	IF (
		@StartDate IS NULL
		OR @EndDate IS NULL
		)
	BEGIN
		SELECT '<span style=''display: block;text-align:center''>Date interval must be added in order to see results</span>' Message

		RETURN
	END

	; WITH CTE
	AS (
		SELECT DISTINCT LTRIM(RTRIM(a.FirstName)) + ' ' + LTRIM(RTRIM(a.LastName)) AS [Name]
			,d.[Email]
			,ISNULL(e.[Phone], '') AS [Phone]
			,c.[Rate The Site]
			,f.[Message]
			,c.[Visitor Type]
			,a.[DateCreated]
		FROM Contact a WITH (NOLOCK)
		INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
		INNER JOIN Contact_FeedbackInquiries c WITH (NOLOCK) ON a.IdContact = c.Idcontact
		INNER JOIN ContactEmails d WITH (NOLOCK) ON a.IdContact = d.Idcontact
		LEFT JOIN ContactPhones e WITH (NOLOCK) ON a.IdContact = e.Idcontact
		INNER JOIN LeadRecordAssociation f WITH (NOLOCK) ON b.IdLead = f.IdLead
		WHERE b.IdLeadType = @Feedback_Idleadtype
			AND CONVERT(VARCHAR(10), a.Datecreated, 121) BETWEEN CONVERT(VARCHAR(10), @StartDate, 121)
				AND CONVERT(VARCHAR(10), @EndDate, 121)
		)
		,CTE1
	AS (
		SELECT [Name]
			,[Email]
			,[Phone]
			,[Rate The Site]
			,[Message]
			,[Visitor Type]
			,[DateCreated]
		FROM CTE a
		INNER JOIN Configuration_Feedback_VisitorType b ON LTRIM(RTRIM(a.[Visitor Type])) = LTRIM(RTRIM(b.[VisitorType]))
		WHERE (
				b.Id = CASE 
					WHEN @VisitorType <> 0
						THEN @VisitorType
					END
				OR 1 = CASE 
					WHEN @VisitorType = 0
						THEN 1
					END
				)
		)
	SELECT *
	FROM CTE1
	WHERE (
			(
				ISNULL(@SearchTerm, '') <> ''
				AND (
					[Name] LIKE '%' + @SearchTerm + '%'
					OR [Email] LIKE '%' + @SearchTerm + '%'
					OR [Phone] LIKE '%' + @SearchTerm + '%'
					)
				)
			OR (
				ISNULL(@Message, '') <> ''
				AND [Message] LIKE '%' + @Message + '%'
				)
			OR (
				ISNULL(@RatetheSite, '') <> ''
				AND [Rate The Site] LIKE '%' + @RatetheSite + '%'
				)
			OR (
				1 = CASE 
					WHEN (
							ISNULL(@SearchTerm, '') = ''
							AND ISNULL(@Message, '') = ''
							AND ISNULL(@RatetheSite, '') = ''
							)
						THEN 1
					END
				)
			)
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetFeedbackInquiries
	TO [crm]