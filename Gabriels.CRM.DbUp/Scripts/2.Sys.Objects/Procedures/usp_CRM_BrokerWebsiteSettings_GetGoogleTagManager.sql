SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteSettings_GetGoogleTagManager] @IdAppUser INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN AppUser_Contexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IsDefault = 1
		AND b.IdAppUser = @IdAppUser

	SELECT GoogleTagManagerId
	FROM BrokerWebsite_SettingsGoogle
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteSettings_GetGoogleTagManager
	TO [crm]