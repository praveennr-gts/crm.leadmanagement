SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.[usp_Report_GetFeedback_Inquiries] @IdAccountgroup INT
	,@IdAccount INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@SearchTerm NVARCHAR(100) = NULL
	,@RatetheSite NVARCHAR(500) = NULL
	,@Message NVARCHAR(MAX) = NULL
	,@VisitorType NVARCHAR(500)= NULL
AS
BEGIN
	SELECT [Name]
		,[Email]
		,[Phone]
		,[Rate the Site] 
		,[Message] 
		,[Visitor Type] 
		,[DateCreated]
	FROM Feedback_Inquiries WITH (NOLOCK)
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
				AND [Rate the Site] LIKE '%' + @RatetheSite + '%'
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
	ON [dbo].usp_Report_GetFeedback_Inquiries
	TO [crm]