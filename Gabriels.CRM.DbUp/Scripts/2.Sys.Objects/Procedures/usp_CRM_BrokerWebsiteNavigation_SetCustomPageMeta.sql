SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteNavigation_SetCustomPageMeta] @IdAppUser INT
	,@PageId INT
	,@Meta NVARCHAR(MAX)
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	UPDATE BrokerWebsite_CustomPage
	SET Metadata = @Meta
	WHERE IdWebsite = @IdWebsite
		AND Id = @PageId
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteNavigation_SetCustomPageMeta
	TO [crm]