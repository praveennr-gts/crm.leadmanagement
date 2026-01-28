SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetCustomerLeadSource] @IdAccountGroup INT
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

	SELECT IdLeadType
		,[Name] AS [Lead Source]
	INTO #LeadSource_Leadtypes
	FROM Configuration_Website_LeadTypes
	WHERE idwebsite = 434

	SELECT a.IdContact
		,a.IdContactStatus
		,b.IdLeadType
	INTO #LeadSource_Leads
	FROM Contact a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	WHERE CONVERT(VARCHAR, a.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, a.DateCreated, 101) <= @EndDate
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 1
		AND a.IdAgent = ISNULL(@LoginIdAgent, a.IdAgent)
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

	SELECT DISTINCT a.IdLeadType
		,COUNT(b.IdContact) AS [Total Leads]
	INTO #Leadsource_TotalLeads
	FROM #LeadSource_Leadtypes a
	LEFT JOIN #LeadSource_Leads b ON a.IdLeadType = b.IdLeadType
	GROUP BY a.IdLeadType

	SELECT IdLeadType
		,COUNT(IdContactStatus) AS Presentation
	INTO #LeadSource_Presentation
	FROM #LeadSource_Leads
	WHERE IdContactStatus = 150
	GROUP BY IdLeadType

	SELECT IdLeadType
		,COUNT(IdContactStatus) AS Proposal
	INTO #LeadSource_Proposal
	FROM #LeadSource_Leads
	WHERE IdContactStatus = 170
	GROUP BY IdLeadType

	SELECT IdLeadType
		,COUNT(IdContactStatus) AS Agreements
	INTO #LeadSource_Agreements
	FROM #LeadSource_Leads
	WHERE IdContactStatus = 180
	GROUP BY IdLeadType

	SELECT IdLeadType
		,COUNT(IdContactStatus) AS Closed
	INTO #LeadSource_Closed
	FROM #LeadSource_Leads
	WHERE IdContactStatus = 60
	GROUP BY IdLeadType

	DECLARE @FinalReportData AS TABLE (
		[Lead Source] VARCHAR(200)
		,[Total Leads] INT
		,Presentation INT
		,Proposal INT
		,Agreement INT
		,Closed INT
		)

	INSERT INTO @FinalReportData (
		[Lead Source]
		,[Total Leads]
		,Presentation
		,Proposal
		,Agreement
		,Closed
		)
	SELECT DISTINCT a.[Lead Source]
		,b.[Total Leads]
		,c.Presentation
		,d.Proposal
		,e.Agreements
		,f.Closed
	FROM #LeadSource_Leadtypes a
	LEFT JOIN #Leadsource_TotalLeads b ON a.IdLeadType = b.IdLeadType
	LEFT JOIN #LeadSource_Presentation c ON a.IdLeadType = c.IdLeadType
	LEFT JOIN #LeadSource_Proposal d ON a.IdLeadType = d.IdLeadType
	LEFT JOIN #LeadSource_Agreements e ON a.IdLeadType = e.IdLeadType
	LEFT JOIN #LeadSource_Closed f ON a.IdLeadType = f.IdLeadType

	SELECT '<center>' + ISNULL([Lead Source], '') + '</center>' AS [Lead Source]
		,'<center>' + ISNULL(CAST([Total Leads] AS VARCHAR), '') + '</center>' AS [Total Leads]
		,'<center>' + ISNULL(CAST(Presentation AS VARCHAR), '') + '</center>' AS [Presentation]
		,'<center>' + ISNULL(CAST(Proposal AS VARCHAR), '') + '</center>' AS [Proposal]
		,'<center>' + ISNULL(CAST(Agreement AS VARCHAR), '') + '</center>' AS [Agreement]
		,'<center>' + ISNULL(CAST(Closed AS VARCHAR), '') + '</center>' AS [Closed]
	FROM @FinalReportData
	ORDER BY [Lead Source]
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetCustomerLeadSource
	TO [crm]