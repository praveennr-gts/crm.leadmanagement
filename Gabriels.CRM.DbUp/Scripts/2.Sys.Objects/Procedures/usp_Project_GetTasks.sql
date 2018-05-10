SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_GetTasks') IS NOT NULL
    DROP PROCEDURE usp_Project_GetTasks
GO

CREATE PROCEDURE [dbo].[usp_Project_GetTasks]
	@IdAppUser INT,
	@Status SMALLINT = NULL,
	@IdListing  VARCHAR(100)=NULL,
	@IdTaskType VARCHAR(128)=NULL,	-- comma separated list of ids
	@ExcludeClosedTasks BIT = 0,
	@IdTaskTypeGroup INT=NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdRecordType INT,@IdAccount INT,@IdAccountGroup INT,
	@IdWebsite INT, @IdClosedTaskStatus INT

	 

	SELECT @IdRecordType=RecordType,@IdAccount=IdAccount,@IdAccountGroup=IdAccountGroup FROM AppUser where IdAppUser=@IdAppUser

	SELECT @IdWebsite=IdWebsite from Cache_ParentAccounts where IdAccount=@IdAccount AND IdAccountGroup=@IdAccountGroup

	SELECT @IdClosedTaskStatus = IdStatus FROM Project_TaskStatuses WHERE [Name]='Closed'
	
		SELECT T.IdTask,
			T.IdWebsite,
			T.IdParentTask,
			PT.IdTaskRef AS IdParentTaskRef,
			T.IdListing,
			T.Title,
			T.Description,
			T.IdStatus,           
			T.DateCreated,
			T.DateUpdated,
			T.CreatedBy,
			LTRIM(RTRIM(ISNULL(AP1.FirstName,'')+' '+ISNULL(AP1.LastName,''))) AS CreatedBy_FullName ,
			T.UpdatedBy,
			ISNULL(T.Assignee , 0) AS Assignee,
			LTRIM(RTRIM(ISNULL(AP2.FirstName,'')+' '+ISNULL(AP2.LastName,''))) AS Assignee_FullName ,
			T.StartDate,
			T.DueDate,
			T.IsAutoCreated,
			T.IdTaskRef,
			T.Watchers,
			T.Type as IdType,
			T.IdTaskType,
			T.Address
		FROM dbo.Project_Tasks T
			LEFT JOIN Project_Tasks PT
				ON T.IdParentTask = PT.IdTask
			INNER JOIN AppUser AP1
				ON T.CreatedBy = AP1.IdAppUser

			inner JOIN dbo.Project_TaskTypes PTT
				ON T.IdTaskType=PTT.IdProjectTaskType

			LEFT JOIN AppUser AP2 -- Assignee could be empty during routing process
				ON T.Assignee = AP2.IdAppUser
		WHERE (T.CreatedBy = @IdAppUser
				OR T.Assignee = @IdAppUser
				OR ','+ISNULL(T.Watchers,'')+',' LIKE '%,'+CAST(@IdAppUser AS VARCHAR(10))+',%'
				OR (T.Reporter=@IdAppUser AND dbo.udf_IsUserAuthorized(@IdAppUser, 'view-pmp-task') = 1)
				OR dbo.udf_IsUserAuthorized(@IdAppUser, 'view-all-pmp-task-admin') = 1
				)
		AND T.IdStatus = CASE WHEN @Status IS NULL THEN T.IdStatus ELSE @Status END
		AND T.IdListing=ISNULL(@IdListing,T.IdListing)
		AND T.Active=1
		AND (@IdTaskType IS NULL OR T.IdTaskType IN (SELECT [value] FROM fn_split (@IdTaskType, ',')))
		AND T.IdWebsite=@IdWebsite
		AND (@ExcludeClosedTasks = 0 OR T.IdStatus <> @IdClosedTaskStatus)
		AND (ISNULL(@IdTaskTypeGroup,'')='' OR PTT.IdTaskTypeGroup=@IdTaskTypeGroup)
		ORDER BY  T.IdTask DESC
		
	
END

GO

GRANT EXEC ON [dbo].[usp_Project_GetTasks] TO [crm]