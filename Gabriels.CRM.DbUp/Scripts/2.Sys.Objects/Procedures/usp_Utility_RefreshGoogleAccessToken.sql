SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_RefreshGoogleAccessToken]
AS
BEGIN
	
	DECLARE @DefaultGoogleSyncKey NVARCHAR(MAX)

	SET @DefaultGoogleSyncKey = (SELECT [Key] FROM Configuration_GoogleSync WHERE IdWebsite = 0)

	SELECT DISTINCT a.AuthenticationToken
		,CASE WHEN (cgs.IdWebsite IS NULL) THEN @DefaultGoogleSyncKey ELSE cgs.[key] END AS GoogleSyncRefreshToken
		,dbo.udf_CRM_GetEnvironmentVariable('GoogleSyncConfiguration') AS GoogleSyncConfiguration
	FROM dbo.AppUser a WITH (NOLOCK)
	INNER JOIN dbo.AppUser_GoogleSync b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN dbo.AppUser_Contexts ac WITH (NOLOCK) ON a.IdAppUser = ac.IdAppUser AND ac.IsDefault = 1
	INNER JOIN dbo.Cache_ParentAccounts cp WITH (NOLOCK) ON cp.IdAccount = ac.IdAccount AND cp.IdAccountGroup = ac.IdAccountGroup
	LEFT JOIN dbo.Configuration_GoogleSync cgs WITH (NOLOCK) ON cgs.IdWebsite = cp.IdWebsite
	WHERE b.GoogleSyncEnabled = 1
		AND ISNULL(b.GoogleSyncExpirationDate, 0) <= DATEADD(minute, 10,GetDate())
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_RefreshGoogleAccessToken
	TO [crm]

