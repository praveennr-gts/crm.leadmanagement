SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetFollowUpLead') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetFollowUpLead
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetFollowUpLead] 
@IdAppUserContext INT = NULL
AS
BEGIN

Declare @RoleName VARCHAR(100)
		,@AssignmentType VARCHAR(100)
		,@IdWebsite INT = NULL

		select  @IdWebsite=IdWebsite
		From Cache_ParentAccounts a
		Inner Join AppUser_Contexts b
		ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
		Where b.IdAppUserContext=@IdAppUserContext

		SELECT @RoleName = RoleName
				FROM Roles a
				INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
				INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
				INNER JOIN AppUser d ON c.IdAppUser = d.IdAppUser
				WHERE c.IdAppUserContext=@IdAppUserContext

		IF @RoleName = 'City Realty Manager'
			SET @AssignmentType = 'city-realty'

		IF @RoleName = 'Clearing Center Manager'
			SET @AssignmentType = 'clearing-center'



	IF EXISTS (
			SELECT 1
			FROM Configuration_FollowUpLead
			WHERE IdWebsite = @IdWebsite AND ISNULL(AssignmentType,'')=ISNULL(@AssignmentType,'')
			)
		SELECT *
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = @IdWebsite AND ISNULL(AssignmentType,'')=ISNULL(@AssignmentType,'')
	ELSE
		SELECT *
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = 0
END

GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetFollowUpLead
	TO [crm]
