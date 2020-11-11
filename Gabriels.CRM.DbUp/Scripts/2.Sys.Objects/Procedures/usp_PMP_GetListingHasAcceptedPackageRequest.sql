SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PMP_GetListingHasAcceptedPackageRequest') IS NOT NULL
    DROP PROCEDURE usp_PMP_GetListingHasAcceptedPackageRequest
GO

CREATE PROCEDURE [dbo].[usp_PMP_GetListingHasAcceptedPackageRequest]
@IdAppUserContext INT,
@Idlisting VARCHAR(30)
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @IdRecordType INT, @IdAppUser INT
	
	SET @IdAppuser  = (SELECT IdAppuser FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext)

	SELECT @IdRecordType=RecordType FROM [vw_AppUser_AppUserContexts] where IdAppUserContext=@IdAppUserContext


	IF EXISTS(SELECT 1 FROM Project_Tasks WHERE IdTaskType in(3,9) 
				AND IdListing=@IdListing
				AND (CreatedBy=@IdAppUser OR Assignee=@IdAppUser OR InitialAssignee=@IdAppUser OR dbo.udf_IsUserAuthorized(@IdAppUser, 'pmp-task-admin') = 1 OR (Reporter=@IdAppUser AND dbo.udf_IsUserAuthorized(@IdAppUser, 'view-pmp-task') = 1)) 
				AND IdStatus = (SELECT IdStatus	FROM Project_TaskStatuses WHERE Name = 'Accepted'))
	SELECT 1 as 'Result'

	ELSE

	SELECT 0 as 'Result'

END

GO

GRANT EXEC ON [dbo].[usp_PMP_GetListingHasAcceptedPackageRequest] TO [crm]