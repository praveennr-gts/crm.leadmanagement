SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_Report_GetFeedbackInquiries] @IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@SearchTerm NVARCHAR(100) = NULL
	,@RatetheSite NVARCHAR(500) = NULL
	,@Message NVARCHAR(MAX) = NULL
	,@VisitorType NVARCHAR(500) = NULL
AS
BEGIN
	DECLARE @Feedback_Idleadtype INT
	SET @Feedback_Idleadtype = (SELECT IdLeadType FROM Configuration_LeadTypes WHERE [Key] = 'feedback-inquiries')

		;

	WITH CTE
	AS (
		SELECT DISTINCT LTRIM(RTRIM(a.FirstName)) + ' ' + LTRIM(RTRIM(a.LastName)) AS [Name]
			,d.[Email]
			,ISNULL(e.[Phone],'') AS [Phone]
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
		)
	SELECT *
	FROM CTE
	WHERE CONVERT(VARCHAR(10), Datecreated, 121) BETWEEN CONVERT(VARCHAR(10), @StartDate, 121)
			AND CONVERT(VARCHAR(10), @EndDate, 121)
		AND (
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
				ISNULL(@VisitorType, '') <> ''
				AND [Visitor Type] LIKE '%' + @VisitorType + '%'
				)
			OR (
				1 = CASE 
					WHEN (
							ISNULL(@SearchTerm, '') = ''
							AND ISNULL(@Message, '') = ''
							AND ISNULL(@RatetheSite, '') = ''
							AND ISNULL(@VisitorType, '') = ''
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