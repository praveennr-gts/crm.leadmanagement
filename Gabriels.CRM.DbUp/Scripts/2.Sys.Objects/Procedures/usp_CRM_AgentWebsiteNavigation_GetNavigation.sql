/****** Object:  StoredProcedure [dbo].[usp_CRM_AgentWebsiteNavigation_GetNavigation]    Script Date: 25-Sep-26 14:05:22 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_GetNavigation]	@IdAppUser INT

AS

BEGIN

	---RETURN;

	DECLARE @IdWebsite INT, @RecordType INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts A
	INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

	SELECT @RecordType = RecordType FROM AppUser_Contexts WHERE IdAppUser = @IdAppUser

	IF @RecordType = 3

	BEGIN

		IF EXISTS(SELECT TOP 1 1 FROM AgentWebsite_PageManager_ByIdWebsite WHERE IdWebsite = @IdWebsite)
			SELECT CurrentPages
			FROM AgentWebsite_PageManager_ByIdWebsite
			WHERE IdWebsite = @IdWebsite
		ELSE 
			SELECT CurrentPages
			FROM AgentWebsite_PageManager
			WHERE IdAppUser = 0

	END

--	IF @RecordType = 3

--	BEGIN

--		IF EXISTS(SELECT TOP 1 1 FROM [BrokerWebsite_PageManager] WHERE IdWebsite = @IdWebsite)
--			SELECT CurrentPages
--			FROM [BrokerWebsite_PageManager]
--			WHERE IdWebsite = @IdWebsite
--		ELSE 
--			SELECT CurrentPages
--			FROM [BrokerWebsite_PageManager]
--			WHERE IdWebsite = 0 

--	END

	IF @RecordType = 2

	BEGIN

		IF EXISTS(SELECT TOP 1 1 FROM AgentWebsite_PageManager WHERE IdAppUser = @IdAppUser)
			SELECT CurrentPages
			FROM AgentWebsite_PageManager
			WHERE IdAppUser = @IdAppUser 
		ELSE
			SELECT CurrentPages
			FROM AgentWebsite_PageManager
			WHERE IdAppUser = 0 

	END

END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteNavigation_GetNavigation]
	TO [crm]
GO