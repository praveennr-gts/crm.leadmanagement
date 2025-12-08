SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteSettings_SaveGoogleTagManager] @IdAppUser INT
	,@GoogleTagManagerId VARCHAR(500)
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN AppUser_Contexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IsDefault = 1
		AND b.IdAppUser = @IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsite_SettingsGoogle
			WHERE IdWebsite = @IdWebsite
			)
		UPDATE BrokerWebsite_SettingsGoogle
		SET GoogleTagManagerId = @GoogleTagManagerId
		WHERE IdWebsite = @IdWebsite
	ELSE
		INSERT INTO BrokerWebsite_SettingsGoogle (
			IdWebSite
			,GoogleTagManagerId
			)
		SELECT @IdWebsite
			,@GoogleTagManagerId
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteSettings_SaveGoogleTagManager
	TO [crm]