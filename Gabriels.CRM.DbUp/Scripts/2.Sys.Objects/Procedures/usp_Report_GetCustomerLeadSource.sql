SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetCustomerLeadSource] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdLeadType IntTVP ReadOnly
AS
BEGIN
	IF (
			@StartDate IS NULL
			OR @EndDate IS NULL
			)
	BEGIN
		SELECT '<span style=''display: block;text-align:center''>Date interval must be added in order to see results</span>' Message

		RETURN
	END

	DECLARE @IdWebsite INT = 0
		,@LoginIdAgent VARCHAR(300)

	SELECT @LoginIdAgent = CASE 
			WHEN RecordType = 3
				THEN NULL
			ELSE IdAgent
			END
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	DECLARE @FinalReportData AS TABLE (
		CompanyName VARCHAR(500)
		,CreatedDate VARCHAR(300)
		,LeadSource VARCHAR(200)
		,STATUS VARCHAR(200)
		)

	INSERT INTO @FinalReportData (
		CompanyName
		,CreatedDate
		,LeadSource
		,STATUS
		)
	SELECT DISTINCT ISNULL(A.FirstName, '') + ' ' + ISNULL(A.LastName, '')
		,CAST(A.DateCreated AS VARCHAR)
		,C.Name
		,D.Name
	FROM Contact A WITH (NOLOCK)
	INNER JOIN Lead B WITH (NOLOCK) ON A.IdContact = B.IdContact
	LEFT JOIN Configuration_Website_LeadTypes C WITH (NOLOCK) ON C.IdLeadType = B.IdLeadType
		AND C.IdWebsite = @IdWebsite
	LEFT JOIN Configuration_ContactStatus D WITH (NOLOCK) ON D.IdContactStatus = A.IdContactStatus
		AND D.IdWebsite = @IdWebsite
		AND D.IdContactStatus < 1000
	WHERE CONVERT(VARCHAR, A.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, A.DateCreated, 101) <= @EndDate
		AND A.IdAccountGroup = @IdAccountGroup
		AND A.IdAccount = @IdAccount
		AND A.Active = 1
		AND A.IdAgent = ISNULL(@LoginIdAgent, A.IdAgent)
		AND (
			NOT EXISTS (
				SELECT TOP 1 1
				FROM @IdLeadType
				)
			OR B.IdLeadType IN (
				SELECT Value
				FROM @IdLeadType
				)
			)

	SELECT '<center>' + ISNULL(CompanyName, '') + '</center>' AS [Company Name]
		,'<center>' + ISNULL([CreatedDate], '') + '</center>' AS [Created Date]
		,'<center>' + ISNULL(LeadSource, '') + '</center>' AS [Lead Source]
		,'<center>' + ISNULL(STATUS, '') + '</center>' AS [Status]
	FROM @FinalReportData
	ORDER BY [CreatedDate] DESC
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetCustomerLeadSource
	TO [crm]