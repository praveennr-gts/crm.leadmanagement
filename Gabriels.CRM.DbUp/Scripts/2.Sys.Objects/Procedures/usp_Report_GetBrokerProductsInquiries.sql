SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_Report_GetBrokerProductsInquiries] @IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@SearchTerm NVARCHAR(100) = NULL
	,@Message NVARCHAR(100) = NULL
	,@CompanyName NVARCHAR(100) = NULL
	,@Position NVARCHAR(100) = NULL
	,@AgentCount NVARCHAR(300) = NULL
AS
BEGIN
	DECLARE @IdLeadType INT

	SET @IdLeadType = (
			SELECT IdLeadType
			FROM Configuration_LeadTypes
			WHERE [Key] = 'broker-products'
			)
			
	IF (
		@StartDate IS NULL
		OR @EndDate IS NULL
		)
	BEGIN
		SELECT '<span style=''display: block;text-align:center''>Date interval must be added in order to see results</span>' Message

		RETURN
	END		

	;WITH CTE
	AS (
		SELECT DISTINCT a.FirstName + ' ' + a.LastName AS [Name]
			,c.[Email]
			,d.[Phone]
			,e.Name AS [Company Name]
			,h.Name AS [Position]
			,e.EmployeeCount AS [Agent Count]
			,f.Note AS [Message]
			,a.[Datecreated] AS [Date Created]
		FROM Contact a WITH (NOLOCK)
		INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
		LEFT JOIN ContactEmails c WITH (NOLOCK) ON a.IdContact = c.IdContact
		LEFT JOIN ContactPhones d WITH (NOLOCK) ON a.IdContact = d.IdContact
		LEFT JOIN ContactCompanies e WITH (NOLOCK) ON a.IdCompany = e.IdCompany
		LEFT JOIN Contact_Note f WITH (NOLOCK) ON a.IdContact = f.IdContact
		LEFT JOIN ContactTypes g WITH (NOLOCK) ON a.IdContact = g.IdContact
		INNER JOIN Contact_ContactTypes h WITH (NOLOCK) ON g.IdContactType = h.IdContactType
		WHERE b.IdLeadtype = @IdLeadType
			AND a.Active = 1
			AND CONVERT(VARCHAR(10), a.Datecreated, 121) BETWEEN CONVERT(VARCHAR(10), @StartDate, 121)
				AND CONVERT(VARCHAR(10), @EndDate, 121)
		)
	SELECT *
	FROM CTE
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
				ISNULL(@CompanyName, '') <> ''
				AND [Company Name] LIKE '%' + @CompanyName + '%'
				)
			OR (
				ISNULL(@Position, '') <> ''
				AND [Position] LIKE '%' + @Position + '%'
				)
			OR (
				ISNULL(@AgentCount, '') <> ''
				AND [Agent Count] LIKE '%' + @AgentCount + '%'
				)
			OR (
				1 = CASE 
					WHEN (
							ISNULL(@SearchTerm, '') = ''
							AND ISNULL(@Message, '') = ''
							AND ISNULL(@CompanyName, '') = ''
							AND ISNULL(@Position, '') = ''
							AND ISNULL(@AgentCount, '') = ''
							)
						THEN 1
					END
				)
			)
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetBrokerProductsInquiries
	TO [crm]