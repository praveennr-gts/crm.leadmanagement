SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_GetDomain] @IdAppUser INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@PreLaunchSite VARCHAR(500) = NULL

	SELECT @IdWebsite = IdWebsite
		,@PreLaunchSite = WebsiteURL
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT @IdAppUser AS IdAppUser
		,DomainName
		,IsOwnDomain
		,IsSslEnabled
		,SSLCertificateFileName
		,SSLCertificateFilePath
		,IsSslAdded
		,@PreLaunchSite AS PreLaunchSite
	FROM BrokerWebsite_Domain
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_GetDomain
	TO [crm]