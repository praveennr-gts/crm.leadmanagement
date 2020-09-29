SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_GetTaskDetails') IS NOT NULL
	DROP PROCEDURE usp_Project_GetTaskDetails
GO

CREATE PROCEDURE [dbo].[usp_Project_GetTaskDetails] @IdTask INT
	,@IdAppUserContext INT
	,@IdContactTypeGroups VARCHAR(MAX) = ''
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		DECLARE @Logged INT = 0
			,@IdAppUser INT

		SELECT @IdAppUser = IdAppUser
		FROM AppUser_Contexts
		WHERE IdAppUserContext = @IdAppUserContext

		-- Return error if no task found
		IF NOT EXISTS (
				SELECT 1
				FROM Project_Tasks
				WHERE IdTask = @IdTask
				)
			RAISERROR (
					'No Task found!'
					,16
					,1
					);

		DECLARE @TaskName VARCHAR(800)
			,@RecipientListFinal VARCHAR(MAX)

		-- Return error if you are not the valid user
		IF NOT EXISTS (
				SELECT 1
				FROM Project_Tasks
				WHERE IdTask = @IdTask
					AND (
						CreatedBy = @IdAppUser
						OR Assignee = @IdAppUser
						OR InitialAssignee = @IdAppUser
						OR dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'view-all-pmp-task-admin') = 1
						OR (
							Reporter = @IdAppUser
							AND dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'view-pmp-task') = 1
							)
						)
				)
			RAISERROR (
					'You don''t have access to this task'
					,16
					,1
					);

		DECLARE @IdListing VARCHAR(MAX)

		SELECT @IdListing = PT.IdListing
			,@TaskName = IdTaskType
		FROM dbo.Project_Tasks PT WITH (NOLOCK)
		INNER JOIN dbo.Project_TaskTypes PTT WITH (NOLOCK) ON PT.IdTaskType = PTT.IdProjectTaskType
		WHERE PT.IdTask = @IdTask

		SELECT @Logged = SUM(TimeLoggedInMinutes)
		FROM dbo.[Project_Worklog]
		WHERE IdTask = @IdTask

		IF @TaskName LIKE '%Approval Queue%Eblast%'
		BEGIN
			DECLARE @IdContacts VARCHAR(MAX)
				,@IdStatusGroups VARCHAR(MAX)
				,@IdTagGroups VARCHAR(MAX)
				,@IdLeadTypeGroups VARCHAR(MAX)
				,@RecipientType VARCHAR(200)
				,@RecipientList VARCHAR(MAX)
				,@sql NVARCHAR(max)

			CREATE TABLE #Recipient (Recipient VARCHAR(max))

			SELECT @IdContacts = IdContacts
				,@IdStatusGroups = IdStatusGroups
				,@IdTagGroups = IdTagGroups
				,@IdLeadTypeGroups = IdLeadTypeGroups
				,@IdContactTypeGroups = IdContactTypeGroups
			FROM ApprovalQueue_Tasks_EmailDetails
			WHERE IdTask = @IdTask

			IF ISNULL(@IdContacts, '') <> ''
			BEGIN
				SET @RecipientType = 'Contacts '
				SET @sql = 'SELECT STUFF( (SELECT '','' + ISNULL(FirstName,'''')+'' ''+ISNULL(LastName,'''') FROM dbo.Contact WHERE IdContact IN(' + @IdContacts + ') FOR XML PATH ('''')), 1, 1, '''')'

				INSERT INTO #Recipient
				EXEC sp_executesql @sql
			END
			ELSE IF ISNULL(@IdStatusGroups, '') <> ''
			BEGIN
				SET @RecipientType = 'Lead Status '
				SET @sql = 'SELECT STUFF( (SELECT DISTINCT '','' + ISNULL(Name,'''') FROM dbo.Configuration_ContactStatus WHERE IdContactStatus IN(' + @IdStatusGroups + ') FOR XML PATH ('''')), 1, 1, '''')'

				INSERT INTO #Recipient
				EXEC sp_executesql @sql
			END
			ELSE IF ISNULL(@IdTagGroups, '') <> ''
			BEGIN
				SET @RecipientType = 'Tag '

				INSERT INTO #Recipient
				SELECT @IdTagGroups
			END
			ELSE IF ISNULL(@IdLeadTypeGroups, '') <> ''
			BEGIN
				SET @RecipientType = 'Lead Types '
				SET @sql = 'SELECT STUFF( (SELECT '','' + ISNULL(Name,'''') FROM dbo.LeadType WHERE IdleadType IN(' + @IdLeadTypeGroups + ') FOR XML PATH ('''')), 1, 1, '''')'

				INSERT INTO #Recipient
				EXEC sp_executesql @sql
			END
			ELSE IF ISNULL(@IdContactTypeGroups, '') <> ''
			BEGIN
				SET @RecipientType = 'Contact Types '
				SET @sql = 'SELECT STUFF( (SELECT '','' + ISNULL(Name,'''') FROM dbo.Contact_ContactTypes WHERE IdContactType IN(' + @IdContactTypeGroups + ') FOR XML PATH ('''')), 1, 1, '''')'

				INSERT INTO #Recipient
				EXEC sp_executesql @sql
			END

			SELECT @RecipientListFinal = @RecipientType + Recipient
			FROM #Recipient
		END

		-- Get Main Task Details
		SELECT T.IdTask
			,T.IdWebsite
			,T.IdParentTask
			,PTA.IdAgent
			---,@IdListing as 'IdListing'
			,T.IdListing
			,T.Title
			,T.Description
			,T.IdStatus
			,PS.Name AS StatusName
			,T.DateCreated
			,T.DateUpdated
			,T.CreatedBy
			,LTRIM(RTRIM(ISNULL(AP1.FirstName, '') + ' ' + ISNULL(AP1.LastName, ''))) AS CreatedBy_FullName
			,T.UpdatedBy
			,T.Assignee
			,LTRIM(RTRIM(ISNULL(AP2.FirstName, '') + ' ' + ISNULL(AP2.LastName, ''))) AS Assignee_FullName
			,T.StartDate
			,T.DueDate
			,T.IsAutoCreated
			,T.Watchers
			,T.IdTaskRef
			---,ISNULL(T.Address,ISNULL(RL.Title,'')) as Address
			,ISNULL(PT.IdTaskRef, '') AS 'IdParentTaskRef'
			,T.Type AS 'IdType'
			,TT.Name AS 'Type'
			,TC.Name AS 'Category'
			,T.IdTaskType
			,PTT.IdTaskTypeGroup
			,PTT.Name AS 'ProjectTaskType'
			--,Logged	=ISNULL(CONVERT(char(8), DATEADD(MINUTE, @Logged, ''), 114),'00:00')
			,Logged = @Logged
			---,ISNULL(PR.Rating,'') as 'Rating',
			,T.Address
			,T.Active
			,CASE T.IdStatus
				WHEN PTT.ClosedStatusId
					THEN 1
				ELSE 0
				END AS IsClosed
			,ISNULL(CL.AccountAddress1, CP.AccountName) + ', ' + ISNULL(CL.AccountAddressCity, '') + ', ' + ISNULL(CL.AccountAddressState, '') + ', ' + ISNULL(CL.AccountAddressZip, '') AS OfficeName
			,ate.Subject
			,@RecipientListFinal AS Recipients
			,ate.BCCAddress
		FROM Project_Tasks T
		LEFT JOIN dbo.vw_AppUser_AppUserContexts AP1 ON T.CreatedBy = AP1.IdAppUser
			AND AP1.DefaultContext = 1
		LEFT JOIN dbo.vw_AppUser_AppUserContexts AP2 ON T.Assignee = AP2.IdAppUser
			AND AP2.DefaultContext = 1
		LEFT JOIN RecordLookup RL ON T.IdListing = RL.IdRecord
		LEFT JOIN Project_Tasks PT ON T.IdParentTask = PT.IdTask
		LEFT JOIN AOD_TaskType TT ON T.Type = TT.IdTaskType
		INNER JOIN Project_TaskTypes PTT ON T.IdTaskType = PTT.IdProjectTaskType
		LEFT JOIN AOD_TaskCategories TC ON TT.IdTaskCategory = TC.IdTaskCategory
		LEFT JOIN Project_Tasks_AEDetails PTA ON T.IdTask = PTA.IdTask
		LEFT JOIN Project_TaskStatuses PS ON T.IdStatus = PS.IdStatus
		LEFT JOIN Cache_ParentAccounts cp ON Ap1.IdAccountGroup = cp.IdAccountGroup
			AND ap1.IdAccount = cp.IdAccount
		LEFT JOIN Cache_Accounts_LocationInfo CL ON CP.IdAccount = CL.IdAccount
			AND CP.IdAccountGroup = CL.IdAccountGroup
		LEFT JOIN ApprovalQueue_Tasks_EmailDetails ate ON T.IdTask = ate.IdTask
		WHERE T.IdTask = @IdTask
			AND T.Active = 1
	END TRY

	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);

		SELECT 1 AS Result;
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].[usp_Project_GetTaskDetails]
	TO [crm]