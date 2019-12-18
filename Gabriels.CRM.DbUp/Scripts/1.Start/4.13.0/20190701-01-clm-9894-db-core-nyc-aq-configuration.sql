IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE COLUMN_NAME = 'IdDocumentType'
			AND TABLE_NAME = 'Configuration_AQApprovers'
		)
	ALTER TABLE Configuration_AQApprovers ADD [IdDocumentType] INT NULL

DECLARE @IdAppUser INT

SELECT @IdAppUser = IdAppuser
FROM Appuser
WHERE IdAccountGroup = 562
	AND Email = 'cvincent@corenyc.com'

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_AQApprovers
		WHERE IdWebSite = 562
			AND IdAppUser = @IdAppUser
		)
	INSERT INTO Configuration_AQApprovers (
		IdWebSite
		,IdAppUser
		,[IdDocumentType]
		)
	SELECT 526
		,@IdAppUser
		,2
ELSE
	UPDATE Configuration_AQApprovers
	SET [IdDocumentType] = 2
	WHERE IdWebSite = 562
		AND IdAppUser = @IdAppUser

SELECT @IdAppUser = IdAppuser
FROM Appuser
WHERE IdAccountGroup = 562
	AND Email = 'bwinsness@corenyc.com'

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_AQApprovers
		WHERE IdWebSite = 562
			AND IdAppUser = @IdAppUser
		)
	INSERT INTO Configuration_AQApprovers (
		IdWebSite
		,IdAppUser
		,[IdDocumentType]
		)
	SELECT 526
		,@IdAppUser
		,1
ELSE
	UPDATE Configuration_AQApprovers
	SET [IdDocumentType] = 1
	WHERE IdWebSite = 562
		AND IdAppUser = @IdAppUser

IF NOT EXISTS (
		SELECT 1
		FROM Project_Workflows
		WHERE [Name] = 'CORE NYC Approval Queue - Print Document'
		)
	INSERT INTO Project_Workflows
	SELECT 'CORE NYC Approval Queue - Print Document'

DECLARE @IdWorkFlow INT
	,@IdWorkFlow_DE INT

SELECT @IdWorkFlow = IdWorkFlow
FROM Project_Workflows
WHERE [Name] = 'CORE NYC Approval Queue - Print Document'

SELECT @IdWorkFlow_DE = IdWorkFlow
FROM Project_Workflows
WHERE [Name] = 'DE - Approval Queue - Print Document'

--INSERT INTO Project_WorkflowTransitions
SELECT @IdWorkFlow
	,a.IdStatus
	,a.IdTransition
	,a.IdStatusDestination
	,a.TransitionOrder
	,a.DefaultRole
	,a.DefaultAssignee
	,a.STATIC
	,a.DisplayAsShortcut
	,a.PostTransitionEmailId
	,a.PreTransitionEmailId
	,a.PreTransitionSMSId
	,a.PostTransitionSMSId
FROM Project_WorkflowTransitions a
LEFT JOIN (
	SELECT IdWorkflow
		,IdStatus
		,IdTransition
		,IdStatusDestination
		,TransitionOrder
		,DefaultRole
		,DefaultAssignee
		,STATIC
		,DisplayAsShortcut
		,PostTransitionEmailId
		,PreTransitionEmailId
		,PreTransitionSMSId
		,PostTransitionSMSId
	FROM Project_WorkflowTransitions
	WHERE IdWorkflow = @IdWorkFlow
	) b ON isnull(a.idstatus, '') = isnull(b.IdStatus, '')
	AND a.IdTransition = b.IdTransition
	AND a.IdStatusDestination = b.IdStatusDestination
WHERE a.IdWorkflow = @IdWorkFlow_DE
	AND b.IdWorkflow IS NULL
	
DECLARE @IdTaskTypeGroup INT 

SELECT @IdTaskTypeGroup = IdTaskTypeGroup FROM Project_TaskTypeGroups WHERE [Name] = 'Approval Queue'

IF NOT EXISTS (
		SELECT 1
		FROM Project_TaskTypes
		WHERE IdWebsite = 562
			AND [Name] = 'CORE NYC Approval Queue - Print Document'
		)
	INSERT INTO Project_TaskTypes (
		IdProjectTaskType
		,[Name]
		,IdTaskTypeGroup
		,IdWorkFlow
		,IdWebsite
		,ClosedStatusId
		,DefaultAssignee
		)
	SELECT @IdWorkFlow
		,'CORE NYC Approval Queue - Print Document'
		,@IdTaskTypeGroup
		,@IdWorkFlow
		,562
		,6
		,NULL

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'aq-approval-print'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.IdWebSite = 562

UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'enableApprovalQueue', 'true')
WHERE IdAccountGroup = 562
GO
