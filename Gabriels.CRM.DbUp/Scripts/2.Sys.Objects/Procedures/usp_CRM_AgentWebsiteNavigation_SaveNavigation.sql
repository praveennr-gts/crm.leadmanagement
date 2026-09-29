/****** Object:  StoredProcedure [dbo].[usp_CRM_AgentWebsiteNavigation_SaveNavigation]    Script Date: 25-Sep-26 22:12:40 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_SaveNavigation]	@IdAppUser INT
	,@CurrentPages NVARCHAR(MAX)

AS

BEGIN

	DECLARE @IdWebsite INT, @RecordType INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts A
	INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

	SELECT @RecordType = RecordType FROM AppUser_Contexts WHERE IdAppUser = @IdAppUser

	IF @RecordType = 3

	BEGIN

		UPDATE AgentWebsite_PageManager_ByIdWebsite
		SET CurrentPages = @CurrentPages
		WHERE IdWebsite = @IdWebsite 

		IF @@ROWCOUNT < 1
			INSERT INTO AgentWebsite_PageManager_ByIdWebsite (
				IdWebsite
				,CurrentPages
				)
			SELECT @IdWebsite ,@CurrentPages
	END

	IF @RecordType = 2
	BEGIN

		UPDATE AgentWebsite_PageManager
			SET CurrentPages = @CurrentPages,
				AreServiceAreaNodesValid = 1
			WHERE IdAppUser = @IdAppUser 

		IF @@ROWCOUNT < 1
			INSERT INTO AgentWebsite_PageManager (
				IdAppUser
				,CurrentPages
				,AreServiceAreaNodesValid
				)
			SELECT @IdAppUser
				,@CurrentPages
				,1

		INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
			SELECT @IdAppUser, GETDATE(), 0

	END

END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteNavigation_SaveNavigation]
	TO [crm]
GO