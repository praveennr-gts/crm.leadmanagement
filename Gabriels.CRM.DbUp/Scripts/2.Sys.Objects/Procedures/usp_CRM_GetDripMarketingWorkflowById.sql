SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetDripMarketingWorkflowById] @IdAppUserContext INT
	,@IdDripMarketingWorkflow INT
AS
BEGIN
	DECLARE @IdAccount INT
	DECLARE @IdAccountGroup INT
	DECLARE @IdAgent VARCHAR(50)
	DECLARE @AllowUpdate CHAR(1)
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT *
			FROM dbo.DripMarketingWorkflow
			WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
				AND IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR @IdAccount = 0
					OR AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND IdAgent = ISNULL(@IdAgent, IdAgent)
			)
		SET @AllowUpdate = 'Y'
	ELSE
		SET @AllowUpdate = 'N'

	CREATE TABLE #Temp (
		IdDripMarketingWorkflow INT
		,Name VARCHAR(200)
		,[Description] VARCHAR(2000)
		,Duration VARCHAR(200)
		,CountActiveRecipient INT
		,AllowUpdate CHAR(1)
		,Active CHAR(1)
		,FixedDate CHAR(1)
		,DelayUnit INT
		)

	INSERT INTO #Temp
	SELECT [IdDripMarketingWorkflow]
		,[Name]
		,[Description]
		,CASE 
			WHEN ISNULL(x.FixedDate, 'N') = 'Y'
				THEN 'N/A'
			ELSE CONVERT(VARCHAR(10), ISNULL((
							SELECT MAX(DelayInDays)
							FROM dbo.DripMarketingWorkflowTask
							WHERE IdDripMarketingWorkflow = x.IdDripMarketingWorkflow
								AND Active = 'Y'
							), 0))
			END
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
		,AllowUpdate = @AllowUpdate
		,Active = x.Active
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
					IdAgent = ISNULL(@IdAgent, IdAgent)
					OR IdAgent = ''
					)
				)
			OR (
				IdAccount = 0
				AND IdAccountGroup = 0
				)
			)
		AND x.IdDripMarketingWorkflow = @IdDripMarketingWorkflow
		AND x.Active = 'Y'

	SELECT [IdDripMarketingWorkflow]
		,[Name]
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
		,[CountActiveRecipient]
		,AllowUpdate
		,Active
		,FixedDate
	FROM #Temp
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDripMarketingWorkflowById
	TO [crm]