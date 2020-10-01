SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_GetTasks') IS NOT NULL
	DROP PROCEDURE usp_AQ_GetTasks
GO

CREATE PROCEDURE [dbo].[usp_AQ_GetTasks] @IdAppUserContext INT
	,@IdDocumentType INT = 1
	,@IdStatus INT = NULL
	,@IdOffice INT = NULL
	,@ExcludeApprovedTasks BIT = 0
	,@OfficeState VARCHAR(200) = NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@RecordType INT
		,@IdWebsite INT
		,@IsPrintTaskAdmin BIT = 0
		,@IsEmailTaskAdmin BIT = 0
		,@IdAppUser INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdAgent
		,@IdAppUser=IdAppUser 
	FROM AppUser_Contexts
	WHERE IdAppUserContext=@IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		
	SELECT @IsPrintTaskAdmin = dbo.udf_IsUserAuthorized(@IdAppUser,'aq-print-task-admin')

	SELECT @IsEmailTaskAdmin = dbo.udf_IsUserAuthorized(@IdAppUser,'aq-email-task-admin')
	
		(
				SELECT a.IdTask
					,c.IdOrder
					,c.OrderTitle AS TemplateName
					,'Print' AS TemplateType
					,a.IdStatus
					,b.IdOffice
					,ISNULL(f.AccountAddress1, e.AccountName) + ', ' + ISNULL(f.AccountAddressCity, '') + ', ' + ISNULL(f.AccountAddressZip, '') AS OfficeName
					,f.AccountAddressState AS OfficeState
					,d.FirstName + ' ' + d.LastName AS ReporterName
					,a.DateCreated AS CreatedDate
					,a.IdTaskRef
				FROM dbo.Project_Tasks a WITH (NOLOCK)
				INNER JOIN dbo.ApprovalQueue_Tasks b WITH (NOLOCK) ON a.IdTask = b.IdTask
				INNER JOIN dbo.ApprovalQueue_Tasks_PrintDocumentDetails c WITH (NOLOCK) ON b.IdTask = c.IdTask
				INNER JOIN dbo.vw_AppUser_AppUserContexts d WITH (NOLOCK) ON a.CreatedBy = d.IdAppUser AND d.IdAppUserContext = @IdAppUserContext
				INNER JOIN dbo.Cache_ParentAccounts e WITH (NOLOCK) ON d.IdAccountGroup = e.IdAccountGroup
					AND d.IdAccount = e.IdAccount
				LEFT JOIN dbo.Cache_Accounts_LocationInfo f WITH (NOLOCK) ON d.IdAccountGroup = f.IdAccountGroup
					AND d.IdAccount = f.IdAccount
				WHERE a.IdWebsite = @IdWebsite
					AND (
						a.CreatedBy = @IdAppUser
						OR a.Assignee = @IdAppUser
						OR a.Reporter = @IdAppUser
						OR @IsPrintTaskAdmin = 1
						)
					AND a.IdStatus = ISNULL(@IdStatus, a.IdStatus)
					AND a.Active = 1
					AND b.IdOffice = ISNULL(@IdOffice, b.IdOffice)
					AND 1 = CASE 
						WHEN @ExcludeApprovedTasks = 1
							AND a.IdStatus IN (
								5
								,6
								,12
								)
							THEN 0
						ELSE 1
						END
					AND 1 = CASE 
						WHEN ISNULL(@OfficeState, '') = ''
							THEN 1
						WHEN f.AccountAddressState LIKE '%' + @OfficeState + '%'
							THEN 1
						ELSE 0
						END
				
				UNION ALL
				
				SELECT a.IdTask
					,- 1 AS IdOrder
					,c.TemplateName
					,'Email' AS TemplateType
					,a.IdStatus
					,b.IdOffice
					,ISNULL(f.AccountAddress1, e.AccountName) + ', ' + ISNULL(f.AccountAddressCity, '') + ', ' + ISNULL(f.AccountAddressZip, '') AS OfficeName
					,f.AccountAddressState AS OfficeState
					,d.FirstName + ' ' + d.LastName AS ReporterName
					,a.DateCreated AS CreatedDate
					,a.IdTaskRef
				FROM dbo.Project_Tasks a
				INNER JOIN dbo.ApprovalQueue_Tasks b WITH (NOLOCK) ON a.IdTask = b.IdTask
				INNER JOIN dbo.ApprovalQueue_Tasks_EmailDetails c WITH (NOLOCK) ON b.IdTask = c.IdTask
				INNER JOIN dbo.vw_AppUser_AppUserContexts d WITH (NOLOCK) ON a.CreatedBy = d.IdAppUser AND d.IdAppUserContext = @IdAppUserContext
				INNER JOIN dbo.Cache_ParentAccounts e WITH (NOLOCK) ON d.IdAccountGroup = e.IdAccountGroup
					AND d.IdAccount = e.IdAccount
				LEFT JOIN dbo.Cache_Accounts_LocationInfo f WITH (NOLOCK) ON d.IdAccountGroup = f.IdAccountGroup
					AND d.IdAccount = f.IdAccount
				WHERE a.IdWebsite = @IdWebsite
					AND (
						a.CreatedBy = @IdAppUser
						OR a.Assignee = @IdAppUser
						OR a.Reporter = @IdAppUser
						OR @IsEmailTaskAdmin = 1
						)
					AND a.IdStatus = ISNULL(@IdStatus, a.IdStatus)
					AND a.Active = 1
					AND b.IdOffice = ISNULL(@IdOffice, b.IdOffice)
					AND 1 = CASE 
						WHEN @ExcludeApprovedTasks = 1
							AND a.IdStatus IN (
								5
								,6
								,12
								)
							THEN 0
						ELSE 1
						END
					AND 1 = CASE 
						WHEN ISNULL(@OfficeState, '') = ''
							THEN 1
						WHEN f.AccountAddressState LIKE '%' + @OfficeState + '%'
							THEN 1
						ELSE 0
						END
				)
		ORDER BY IdTask DESC
	END
GO

GRANT EXEC
	ON [dbo].[usp_AQ_GetTasks]
	TO [crm]