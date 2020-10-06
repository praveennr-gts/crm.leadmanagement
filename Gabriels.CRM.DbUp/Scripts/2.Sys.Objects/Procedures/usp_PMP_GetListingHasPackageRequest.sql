SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PMP_GetListingHasPackageRequest') IS NOT NULL
	DROP PROCEDURE usp_PMP_GetListingHasPackageRequest
GO

CREATE PROCEDURE [dbo].[usp_PMP_GetListingHasPackageRequest] -- 443,'122'
	@IdAppUserContext INT
	,@Idlisting VARCHAR(30)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdRecordType INT
		,@IdAppUser INT

	SELECT @IdRecordType = RecordType
		,@IdAppUser = IdAppUser
	FROM [vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT 1
			FROM Project_Tasks
			WHERE IdTaskType IN (
					3
					,9
					)
				AND IdListing = @IdListing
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
				AND IdStatus <> 12
			)
		SELECT 1 AS 'Result'
	ELSE
		SELECT 0 AS 'Result'
END
GO

GRANT EXEC
	ON [dbo].[usp_PMP_GetListingHasPackageRequest]
	TO [crm]