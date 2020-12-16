SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetSharedContactgroupUsage') IS NOT NULL
	DROP PROCEDURE usp_Report_GetSharedContactgroupUsage
GO

CREATE PROCEDURE [dbo].[usp_Report_GetSharedContactgroupUsage] @IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
AS
BEGIN
	-----------------------------------------------------------------------------------------------------------------------------------------------------------
	--Get the Shared IdContactgroup From the Passing IdClients
	------------------------------------------------------------------------------------------------------------------------------------------------------------
	CREATE TABLE #TEMP (
		Id INT Identity(1, 1)
		,IdContactgroup INT
		)

	INSERT INTO #TEMP
	SELECT IdContactgroup
	FROM [CRM].[dbo].ContactGroup WITH (NOLOCK)
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountgroup
		AND IsShared = 'Y'
		OR (
			IdAccount = 0
			AND IdAccountGroup = 0
			AND IsShared = 'Y'
			)

	---------------------------------------------------------------------------------------------------------------------------------------------------------------
	--- Split the IdContactgroup values 
	---------------------------------------------------------------------------------------------------------------------------------------------------------------
	CREATE TABLE #Split (
		IdDripEmail INT
		,IdContacts VARCHAR(max)
		,IdContactgroups VARCHAR(max)
		,AuthenticationToken VARCHAR(max)
		,Idcampaign INT
		,IdRecords VARCHAR(max)
		,ProcessStatus INT
		,Datecreated DATETIME
		,IdContactgroupName VARCHAR(300)
		)

	INSERT INTO #Split
	SELECT IdDripEmail = a.Iddripemail
		,IdContacts = a.IdContacts
		,IdContactgroups = b.Value
		,AuthenticationToken = a.AuthenticationToken
		,IdCampaign = a.idcampaign
		,IdRecords = a.IdRecords
		,ProcessStatus = a.ProcessStatus
		,Datecreated = a.Datecreated
		,IdContactgroupName = cg.Name
	FROM [CRM].[dbo].Queue_DripEmail a WITH (NOLOCK)
	CROSS APPLY dbo.Split(IdContactgroups, ',') b
	LEFT JOIN [CRM].[dbo].ContactGroup cg WITH (NOLOCK) ON b.Value = cg.IdContactGroup
	WHERE IdCampaign <> 0
		AND b.value IN (
			SELECT IdContactgroup
			FROM #TEMP
			)
	ORDER BY IdCampaign

	-------------------------------------------------------------------------------------------------------------------------------------------------------------------
	--- Get the Count of Campaign Email
	--------------------------------------------------------------------------------------------------------------------------------------------------------------------
	CREATE TABLE #TEMP1 (
		[Campaign Date] DATETIME
		,[Campaign Name] VARCHAR(500)
		,[Initiator] VARCHAR(100)
		,[Total Recipients] VARCHAR(100)
		,[Contact Group] VARCHAR(100)
		)

	INSERT INTO #TEMP1
	SELECT c.DateCreated
		,'<a target="_blank" 	href="/MassEmailDetail/' + CONVERT(VARCHAR(20), ISNULL(c.IdCampaign, '')) + '">' + ISNULL(c.Name, '') + '</a>' AS [Campaign Name]
		,b.FirstName + ' ' + b.LastName
		,COUNT(d.IdCampaign)
		,a.IdContactgroupName
	FROM [dbo].#Split a
	INNER JOIN [CRM].[dbo].vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.AuthenticationToken = b.AuthenticationToken
	INNER JOIN [CRM].[dbo].Campaign c WITH (NOLOCK) ON a.IdCampaign = c.IdCampaign
	INNER JOIN [CRM].[dbo].CampaignEmail d WITH (NOLOCK) ON a.IdCampaign = d.IdCampaign
	INNER JOIN [CRM].[dbo].Contact co WITH (NOLOCK) ON d.IdContact = co.IdContact
	INNER JOIN dbo.#TEMP te ON co.IdContactGroup = te.idcontactgroup
	WHERE b.IdAccount = @IdAccount
		AND b.IdAccountGroup = @IdAccountGroup
		AND c.IdCampaignType = 1000
		AND c.Active = 'Y'
	GROUP BY c.DateCreated
		,c.IdCampaign
		,a.IdContactgroupName
		,c.Name
		,b.FirstName + ' ' + b.LastName

	------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	--- Get the Comma Separated value in Contactgroup
	-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	CREATE TABLE #TEMP2 (
		[Campaign Date] DATETIME
		,[Campaign Name] VARCHAR(500)
		,[Initiator] VARCHAR(100)
		,[Total Recipients] VARCHAR(100)
		,[Contact Group] VARCHAR(100)
		)

	INSERT INTO #TEMP2
	SELECT [Campaign Date]
		,[Campaign Name]
		,[Initiator]
		,[Total Recipients]
		,STUFF((
				SELECT ', ' + CAST([Contact Group] AS VARCHAR(100)) [text()]
				FROM #TEMP1
				WHERE [Campaign Date] = t.[Campaign Date]
				FOR XML PATH('')
					,TYPE
				).value('.', 'NVARCHAR(MAX)'), 1, 2, ' ') [Contact Group]
	FROM #TEMP1 t
	GROUP BY [Campaign Date]
		,[Campaign Name]
		,[Total Recipients]
		,[Initiator]

	------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	--- Get the Results
	-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	SELECT [Campaign Date]
		,[Campaign Name]
		,[Contact Group]
		,[Initiator]
		,[Total Recipients]
	FROM #TEMP2
	ORDER BY [Campaign Date]
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GetSharedContactgroupUsage]
	TO [crm]