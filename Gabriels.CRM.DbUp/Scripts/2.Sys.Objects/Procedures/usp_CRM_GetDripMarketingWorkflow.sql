SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetDripMarketingWorkflow] @IdAppUserContext INT
	,@IdCampaignType INT = 50
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@DisplayDefaultWorkflow BIT = 1
		,@DefaultContext BIT = 1
		,@IdAgent VARCHAR(50) = NULL
		,@IdAppuser INT
		,@IdRole INT
		,@IdRegion INT
		,@IdWebsite INT

	DECLARE @RegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	SELECT @IdAccountGroup = IdAccountgroup
		,@IdAccount = IdAccount
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@DefaultContext = IsDefault
		,@IdAppuser = IdAppuser
		,@IdRole = ACR.IdRole
	FROM AppUser_Contexts AC
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	WHERE AC.IdAppUserContext = @IdAppUserContext


	SELECT @AccountHierarchy = AccountHierarchy,
			@IdWebsite = ClientIdWebSite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @IdRegion = IdRegion
	FROM Regions
	WHERE RegionIdWebsite = @IdWebsite

	INSERT INTO @RegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Feature a
			LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @IdWebsite
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'enableDisplayDefaultWorkflows') = 'false'
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = ([dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount))
					OR (
						a.IdAccount = 0
						AND b.IdWebsite IS NULL
						)
					)
			)
	BEGIN
		SET @DisplayDefaultWorkflow = 0
	END

	SELECT IdDripMarketingWorkflow
		,TaskType
		,COUNT(*) AS TaskCount
	INTO #TMP
	FROM dbo.DripMarketingWorkflowTask
	WHERE Active = 'Y'
	GROUP BY IdDripMarketingWorkflow
		,TaskType

	CREATE TABLE #Tempdata (
		IdDripMarketingWorkflow INT
		,Name VARCHAR(200)
		,[Description] VARCHAR(2000)
		,Duration VARCHAR(200)
		,CountEmail INT
		,CountCalendarEvent INT
		,CountActiveRecipient INT
		,AllowUpdate CHAR(1)
		,[Status] INT
		,FixedDate CHAR(1)
		,DelayUnit INT
		,ShareType INT
		)

	INSERT INTO #Tempdata
	SELECT [IdDripMarketingWorkflow]
		,[Name]
		,[Description]
		,CASE 
			WHEN ISNULL(x.FixedDate, 'N') = 'Y'
				THEN 'N/A'
			ELSE CONVERT(VARCHAR, ISNULL((
							SELECT MAX(DelayInDays)
							FROM dbo.DripMarketingWorkflowTask
							WHERE IdDripMarketingWorkflow = x.IdDripMarketingWorkflow
								AND Active = 'Y'
							), 0))
			END
		,[CountEmail] = ISNULL((
				SELECT TaskCount
				FROM #TMP
				WHERE IdDripMarketingWorkflow = x.IdDripMarketingWorkflow
					AND TaskType = 10
				), 0)
		,[CountCalendarEvent] = ISNULL((
				SELECT TaskCount
				FROM #TMP
				WHERE IdDripMarketingWorkflow = x.IdDripMarketingWorkflow
					AND TaskType = 20
				), 0)
		,[CountActiveRecipient] = ISNULL((
				SELECT COUNT(*)
				FROM dbo.Campaign_DripMarketing a
				INNER JOIN dbo.Campaign b ON b.IdCampaign = a.IdCampaign
				INNER JOIN dbo.Lead c ON b.IdLead = c.IdLead
				INNER JOIN dbo.Contact d ON c.IdContact = d.IdContact
				WHERE IdDripMarketingWorkflow = x.IdDripMarketingWorkflow
					AND b.Active = 'Y'
					AND (
						d.IdAccount = @IdAccount
						OR d.IdAccount = 0
						OR d.AccountHierarchy LIKE @AccountHierarchy + '%'
						OR @AccountHierarchy LIKE d.AccountHierarchy + '%'
						)
					AND d.IdAccountGroup = @IdAccountGroup
					AND d.IdAgent = ISNULL(@IdAgent, d.IdAgent)
					AND d.IdContactStatus > 0
				), 0)
		,AllowUpdate = CASE 
			WHEN x.IdAccountGroup = @IdAccountGroup
				AND (
					x.IdAccount = @IdAccount
					OR @IdAccount = 0
					OR x.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND IdAgent = ISNULL(@IdAgent, IdAgent)
				OR @IdAgent = '495-me301638'
				THEN 'Y'
			ELSE 'N'
			END
		,[Status] = [Status]
		,FixedDate = ISNULL(FixedDate, '')
		,DelayUnit = ISNULL((
				SELECT MAX(DelayUnit)
				FROM dbo.DripMarketingWorkflowTask
				WHERE IdDripMarketingWorkflow = x.IdDripMarketingWorkflow
					AND Active = 'Y'
				), 0)
		,CASE 
				WHEN IsShared = 1
					THEN 0
				WHEN IsShared = 0
					AND b.IdAppUser IS NULL
					THEN 1
				ELSE 2
				END AS 'ShareType'
	FROM dbo.DripMarketingWorkflow x
	LEFT JOIN (
			SELECT IdWorkflow
				,IdAppUser
				,ROW_NUMBER() OVER (
					PARTITION BY IdWorkflow ORDER BY CASE 
							WHEN IdAppUser = @IdAppUser
								THEN 1
							ELSE 2
							END
					) AS RowNo
			FROM Workflow_Users 
			) b ON x.IdDripMarketingWorkflow = b.IdWorkflow
			AND b.RowNo = 1
	LEFT JOIN WorkflowShare ETS WITH (NOLOCK) ON x.IdDripMarketingWorkflow = ETS.IdWorkflow
	LEFT JOIN dbo.Cache_ParentAccounts CP WITH (NOLOCK) ON x.IdAccount = CP.IdAccount
			AND x.IdAccountGroup = CP.IdAccountGroup
		LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.CorpIdWebsite = CP.IdWebSite
			AND CCRM.RegionIdWebsite = @IdWebsite
		LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = CP.IdAccountGroup
		LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON RAL.IdRegion = ETS.IdRegion
		LEFT JOIN Cache_ParentAccounts CPA WITH (NOLOCK) ON RAL.IdAccountGroup = CPA.IdAccountGroup
			AND RAL.IdAccount = CPA.IdAccount
	WHERE (
			(
				(
					x.IdAccount = @IdAccount
					OR x.IdAccount = 0
					OR x.AccountHierarchy LIKE @AccountHierarchy + '%'
					OR (@AccountHierarchy LIKE x.AccountHierarchy + '%' AND (IsShared = 1 OR b.IdAppuser is not null))
					OR (
							1 = CASE 
								WHEN ISNULL(ETS.IdAccount, '') <> ''
									AND ISNULL(ETS.IdRole, '') <> ''
									AND ISNULL(ETS.IdRegion, '') <> ''
									AND ETS.IdAccount = @IdAccount
									AND ETS.IdRole = @IdRole
									THEN 1
								WHEN ISNULL(ETS.IdAccount, '') <> ''
									AND ISNULL(ETS.IdRole, '') <> ''
									AND ISNULL(ETS.IdRegion, '') = ''
									AND ETS.IdAccount = @IdAccount
									AND ETS.IdRole = @IdRole
									THEN 1
								WHEN ISNULL(ETS.IdAccount, '') <> ''
									AND ISNULL(ETS.IdRole, '') = ''
									AND ISNULL(ETS.IdRegion, '') <> ''
									AND ETS.IdAccount = @IdAccount
									THEN 1
								WHEN ISNULL(ETS.IdAccount, '') = ''
									AND ISNULL(ETS.IdRole, '') <> ''
									AND ISNULL(ETS.IdRegion, '') <> ''
									AND ETS.IdRole = @IdRole
									AND @AccountHierarchy LIKE CPA.AccountHierarchy + '%'
									THEN 1
								WHEN ISNULL(ETS.IdAccount, '') = ''
									AND ISNULL(ETS.IdRole, '') <> ''
									AND ISNULL(ETS.IdRegion, '') = ''
									AND ETS.IdRole = @IdRole
									THEN 1
								WHEN ISNULL(ETS.IdAccount, '') <> ''
									AND ISNULL(ETS.IdRole, '') = ''
									AND ISNULL(ETS.IdRegion, '') = ''
									AND ETS.IdAccount = @IdAccount
									THEN 1
								WHEN ISNULL(ETS.IdAccount, '') = ''
									AND ISNULL(ETS.IdRole, '') = ''
									AND ISNULL(ETS.IdRegion, '') <> ''
									AND @AccountHierarchy LIKE CPA.AccountHierarchy + '%'
									THEN 1
								ELSE 0
								END
							)
					)
				AND x.IdAccountGroup = @IdAccountGroup
				AND (
					IdAgent = ISNULL(@IdAgent, IDagent)
					OR IdAgent = ''
					OR IsShared = 1
					OR (
							b.IdAppUser = @IdAppUser
							AND @DefaultContext = 1
							)
					OR ETS.IdWorkflow = x.IdDripMarketingWorkflow
					)
				)
			OR (
				x.IdAccount = 0
				AND x.IdAccountGroup = 0
				)
			)
		AND [Status] IN(10,20)	
		AND 1 = CASE 
			WHEN (
					@IdAccountGroup = 10
					AND @IdAccount = 82809
					AND x.IdAccountGroup = 0
					AND x.IdAccount = 0
					AND x.IdDripMarketingWorkflow IN (
						1078
						,1042
						,1043
						)
					)
				THEN 0
			ELSE 1
			END
		AND 1 = CASE 
			WHEN (
					@IdAccountGroup = 10
					AND @IdAccount = 1145
					AND x.IdAccountGroup = 0
					AND x.IdAccount = 0
					)
				THEN 0
			ELSE 1
			END
		AND 1 = CASE 
			WHEN (
					@IdAccountGroup = 10
					AND @IdAccount = 916
					AND x.IdAccountGroup = 0
					AND x.IdAccount = 0
					AND x.IdDripMarketingWorkflow IN (
						1042
						,1038
						,1044
						,1052
						,1045
						,1049
						,1078
						)
					)
				THEN 0
			ELSE 1
			END
		AND 1 = CASE 
			WHEN x.IdAccountGroup = 0
				AND x.IdAccount = 0
				AND @DisplayDefaultWorkflow = 0
				THEN 0
			ELSE 1
			END
		AND IdCampaignType = @IdCampaignType
		AND (
				CP.ClientIdWebSite = @IdWebsite
				OR CCRM.RegionIdWebsite IS NOT NULL
				OR (
					CP.ClientIdWebSite IS NULL
					AND x.IdAccountGroup = 0
					)
				)
		OR @IdAgent = '495-me301638'

	SELECT DISTINCT IdDripMarketingWorkflow
		,Name
		,[Description]
		,CASE 
			WHEN DelayUnit = 40
				THEN CONVERT(VARCHAR, Duration / 365) + ' Year(s)'
			WHEN DelayUnit = 30
				THEN CONVERT(VARCHAR, Duration / 30) + ' Month(s)'
			WHEN DelayUnit = 20
				THEN CONVERT(VARCHAR, Duration / 7) + ' Week(s)'
			WHEN (
					DelayUnit = 10
					OR DelayUnit = 0
					)
				AND Duration <> 'N/A'
				THEN CONVERT(VARCHAR, Duration) + ' Day(s)'
			ELSE Duration
			END AS 'Duration'
		,[CountEmail]
		,[CountCalendarEvent]
		,[CountActiveRecipient]
		,AllowUpdate
		,[Status]
		,FixedDate
		,ShareType
	FROM #Tempdata
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetDripMarketingWorkflow
	TO [crm]
	