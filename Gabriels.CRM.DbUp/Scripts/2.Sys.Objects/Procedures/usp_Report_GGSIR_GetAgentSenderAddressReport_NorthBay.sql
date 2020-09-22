SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GGSIR_GetAgentSenderAddressReport_NorthBay') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_Report_GGSIR_GetAgentSenderAddressReport_NorthBay
END
GO

CREATE PROCEDURE [dbo].[usp_Report_GGSIR_GetAgentSenderAddressReport_NorthBay] @IdAccountgroup INT
	,@IdAccount INT
	,@IdUser INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@Id1 VARCHAR(MAX)

	SET @IdAccount = 83246

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountgroup

	----------------------------------------------------
	--- Regional Wise Get IdAccount
	-----------------------------------------------------
	CREATE TABLE #RegionalAccount (
		Id INT Identity
		,IdAccountGroup INT
		,IdAccount INT
		,WebsiteName VARCHAR(300)
		)

	INSERT INTO #RegionalAccount
	SELECT IdAccountGroup
		,IdAccount
		,WebsiteName
	FROM Cache_ParentAccounts
	WHERE IdWebsite = 561

	------------------------------------------------------------------------------------------------------------
	SET @Id1 = (
			SELECT STUFF((
						SELECT ',' + CAST(IdAccount AS VARCHAR)
						FROM #RegionalAccount
						WHERE IdAccount IN (
								98
								,517
								,632
								,702
								,907
								,2152
								,2196
								,3266
								,3313
								,3501
								,3927
								,4019
								,4208
								,4381
								,4887
								,83362
								,83363
								)
						FOR XML PATH('')
						), 1, 1, '')
			)

	SELECT AgentName = ISNULL(AgentNameFirst, '') + ' ' + ISNULL(AgentNameLast, '')
		,AgentEmail = ISNULL(B.ContactEmail, ISNULL(A.AgentEmail, ''))
		,IdAccount = A.IdAccount
		,IdAccountGroup = A.IdAccountGroup
		,IdWebsite = A.IdWebsite
	INTO #TEMP
	FROM Cache_Agent A
	INNER JOIN dbo.vw_AppUser_AppUserContexts B ON A.IdAgent = B.IdAgent
		AND B.DefaultContext = 1
		AND a.IdAccount = b.IdAccount
		AND A.IdAccountGroup = b.IdAccountGroup
	WHERE a.IdWebsite = @IdWebsite
		AND b.IdAccount IN (
			SELECT VALUE
			FROM dbo.Split(@Id1, ',')
			)
		AND b.IdAccountGroup = @IdAccountgroup

	SELECT AgentName
		,AgentEmail
		,AgentOffice = C.AccountName
	INTO #TEMP1
	FROM #TEMP D
	LEFT JOIN Cache_ParentAccounts C ON D.IdAccount = C.IdAccount
		AND D.IdAccountGroup = C.IdAccountGroup

	SELECT AgentName
		,AgentEmail = CASE 
			WHEN AgentEmail NOT LIKE '%@ggsir.com'
				THEN '<font color=red>' + AgentEmail + '</font>'
			ELSE AgentEmail
			END
	--AgentOffice
	FROM #TEMP1
	ORDER BY AgentName
END
GO

GRANT EXEC
	ON usp_Report_GGSIR_GetAgentSenderAddressReport_NorthBay
	TO [crm]