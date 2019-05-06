SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_CreateGoogleContactGroups') IS NOT NULL
	DROP PROCEDURE usp_Utility_CreateGoogleContactGroups
GO

CREATE PROCEDURE [dbo].[usp_Utility_CreateGoogleContactGroups]
AS
BEGIN
	SELECT a.AuthenticationToken
		,b.GoogleSyncAccessToken
		,dbo.udf_CRM_GetEnvironmentVariable('GoogleSyncConfiguration') AS GoogleSyncConfiguration
	FROM dbo.AppUser a WITH (NOLOCK)
	INNER JOIN dbo.AppUser_GoogleSync b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE b.GoogleSyncEnabled = 1
		AND ISNULL(b.GoogleSyncExpirationDate, 0) > GETDATE()
		AND ISNULL(b.GoogleSyncIdContactFolder, '') = ''
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_CreateGoogleContactGroups
	TO [crm]