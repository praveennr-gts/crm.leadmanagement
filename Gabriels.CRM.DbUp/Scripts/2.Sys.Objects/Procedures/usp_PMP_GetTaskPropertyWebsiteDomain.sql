SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PMP_GetTaskPropertyWebsiteDomain') IS NOT NULL
	DROP PROCEDURE usp_PMP_GetTaskPropertyWebsiteDomain
GO

CREATE PROCEDURE [dbo].[usp_PMP_GetTaskPropertyWebsiteDomain] @IdAppUserContext INT
	,@IdTask INT
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		DECLARE @IdRecordType INT
			,@IdAppUser INT

		SELECT @IdRecordType = RecordType
			,@IdAppUser = IdAppUser
		FROM [vw_AppUser_AppUserContexts]
		WHERE IdAppUserContext = @IdAppUserContext

		-- Return error if you are not the valid user
		IF NOT EXISTS (
				SELECT 1
				FROM Project_Tasks
				WHERE IdTask = @IdTask
					AND (
						CreatedBy = @IdAppUser
						OR Assignee = @IdAppUser
						OR InitialAssignee = @IdAppUser
						OR dbo.udf_IsUserAuthorized(@IdAppUser, 'pmp-task-admin') = 1
						OR (
							Reporter = @IdAppUser
							AND dbo.udf_IsUserAuthorized(@IdAppUser, 'view-pmp-task') = 1
							)
						)
				)
			RAISERROR (
					'You don''t have access to this task'
					,16
					,1
					);

		SELECT IdTask
			,WebsiteDomain
		FROM PropertyMarketing_Tasks_PropertyWebsiteDomains
		WHERE IdTask = @IdTask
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
	ON [dbo].[usp_PMP_GetTaskPropertyWebsiteDomain]
	TO [crm]