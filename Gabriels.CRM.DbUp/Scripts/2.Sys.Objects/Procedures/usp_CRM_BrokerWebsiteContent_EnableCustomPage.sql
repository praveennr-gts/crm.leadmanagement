SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteContent_EnableCustomPage] @IdAppUser INT
	,@PageId INT
	,@Enable BIT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	UPDATE BrokerWebsite_CustomPage
	SET Enabled = @Enable
	WHERE IdWebsite = @IdWebsite
		AND Id = @PageId
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteContent_EnableCustomPage
	TO [crm]