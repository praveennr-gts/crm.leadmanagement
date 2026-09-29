/****** Object:  StoredProcedure [dbo].[usp_CRM_BrokerWebsiteNavigation_GetNavigation]    Script Date: 25-Sep-26 16:44:56 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE OR ALTER   PROCEDURE [dbo].[usp_CRM_BrokerWebsiteNavigation_GetNavigation]	@IdAppUser INT

AS

BEGIN

	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts A
	INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

	IF EXISTS(SELECT TOP 1 1 FROM [BrokerWebsite_PageManager] WHERE IdWebsite = @IdWebsite)
		SELECT CurrentPages
		FROM [BrokerWebsite_PageManager]
		WHERE IdWebsite = @IdWebsite
	ELSE 
		SELECT CurrentPages
		FROM [BrokerWebsite_PageManager]
		WHERE IdWebsite = 0 

END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_BrokerWebsiteNavigation_GetNavigation]
	TO [crm]
GO