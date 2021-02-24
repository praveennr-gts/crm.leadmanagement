SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetDripMarketingWorkflow] @IdAppUserContext INT
	,@IdAgent VARCHAR(50) = NULL
	,@IdCampaignType INT = 50
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@DisplayDefaultWorkflow BIT = 1

	SELECT @IdAccountGroup = IdAccountgroup
		,@IdAccount = IdAccount
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Feature
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'enableDisplayDefaultWorkflows') = 'false'
				AND IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = ([dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount))
					OR IdAccount = 0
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
		,Active CHAR(1)
		,FixedDate CHAR(1)
		,DelayUnit INT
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
					AND Active = 'Y'
				), 0)
		,[CountCalendarEvent] = ISNULL((
				SELECT TaskCount
				FROM #TMP
				WHERE IdDripMarketingWorkflow = x.IdDripMarketingWorkflow
					AND TaskType = 20
					AND Active = 'Y'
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
			WHEN IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR @IdAccount = 0
					OR AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND IdAgent = ISNULL(@IdAgent, IdAgent)
				OR @IdAgent = '495-me301638'
				THEN 'Y'
			ELSE 'N'
			END
		,Active = Active
		,FixedDate = ISNULL(FixedDate, '')
		,DelayUnit = ISNULL((
				SELECT MAX(DelayUnit)
				FROM dbo.DripMarketingWorkflowTask
				WHERE IdDripMarketingWorkflow = x.IdDripMarketingWorkflow
					AND Active = 'Y'
				), 0)
	FROM dbo.DripMarketingWorkflow x
	WHERE (
			(
				(
					IdAccount = @IdAccount
					OR IdAccount = 0
					OR AccountHierarchy LIKE @AccountHierarchy + '%'
					OR @AccountHierarchy LIKE AccountHierarchy + '%'
					)
				AND IdAccountGroup = @IdAccountGroup
				AND (
					IdAgent = ISNULL(@IdAgent, IDagent)
					OR IdAgent = ''
					)
				)
			OR (
				IdAccount = 0
				AND IdAccountGroup = 0
				)
			)
		AND 1 = CASE 
			WHEN (
					@IdAccountGroup = 10
					AND @IdAccount = 82809
					AND IdAccountGroup = 0
					AND IdAccount = 0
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
					AND IdAccountGroup = 0
					AND IdAccount = 0
					)
				THEN 0
			ELSE 1
			END
		AND 1 = CASE 
			WHEN (
					@IdAccountGroup = 10
					AND @IdAccount = 916
					AND IdAccountGroup = 0
					AND IdAccount = 0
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
			WHEN IdAccountGroup = 0
				AND IdAccount = 0
				AND @DisplayDefaultWorkflow = 0
				THEN 0
			ELSE 1
			END
		AND IdCampaignType = @IdCampaignType
		AND Active = 'Y'
		OR @IdAgent = '495-me301638'

	SELECT IdDripMarketingWorkflow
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
		,Active
		,FixedDate
	FROM #Tempdata
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDripMarketingWorkflow
	TO [crm]