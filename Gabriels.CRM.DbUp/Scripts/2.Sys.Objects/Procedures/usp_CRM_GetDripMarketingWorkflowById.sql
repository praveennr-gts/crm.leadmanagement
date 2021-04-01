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
		,@DefaultContext BIT = 1
		,@IdRole INT
		,@IdAppuser INT

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@DefaultContext = IsDefault
		,@IdAppUser = IdAppUser
		,@AccountHierarchy = AccountHierarchy
		,@IdRole = ACR.IdRole
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	WHERE AC.IdAppUserContext = @IdAppUserContext
	

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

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
		,[Status] VARCHAR(100)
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
		,[Status] = x.[Status]
		,FixedDate = ISNULL(FixedDate, '')
		,DelayUnit = ISNULL((
				SELECT MAX(DelayUnit)
				FROM dbo.DripMarketingWorkflowTask
				WHERE IdDripMarketingWorkflow = x.IdDripMarketingWorkflow
					AND Active = 'Y'
				), 0)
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
	LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON RAL.IdRegion = ETS.IdRegion
	LEFT JOIN Cache_ParentAccounts CPA WITH (NOLOCK) ON RAL.IdAccountGroup = CPA.IdAccountGroup
			AND RAL.IdAccount = CPA.IdAccount
	WHERE (
			(
				(
					x.IdAccount = @IdAccount
					OR x.IdAccount = 0
					OR x.AccountHierarchy LIKE @AccountHierarchy + '%'
					OR @AccountHierarchy LIKE x.AccountHierarchy + '%'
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
						OR b.IdAppUser = @IdAppUser
					)
				AND x.IdAccountGroup = @IdAccountGroup
				AND (
					IdAgent = ISNULL(@IdAgent, IdAgent)
					OR IdAgent = ''
					OR b.IdAppUser = @IdAppUser
					OR IsShared = 1
					OR ETS.IdWorkflow = x.IdDripMarketingWorkflow
					OR (
							b.IdAppUser = @IdAppUser
							AND @DefaultContext = 1
							)
					)
				)
			OR (
				x.IdAccount = 0
				AND x.IdAccountGroup = 0
				)
			)
		AND [Status] IN(10,20)
		AND x.IdDripMarketingWorkflow = @IdDripMarketingWorkflow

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
		,[Status]
		,FixedDate
	FROM #Temp
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDripMarketingWorkflowById
	TO [crm]