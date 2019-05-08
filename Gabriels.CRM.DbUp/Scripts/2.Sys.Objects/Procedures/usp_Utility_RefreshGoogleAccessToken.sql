GO

/****** Object:  StoredProcedure [dbo].[usp_Utility_RefreshGoogleAccessToken]    Script Date: 04/26/2019 08:43:36 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[usp_Utility_RefreshGoogleAccessToken]
AS
BEGIN
	SELECT DISTINCT a.AuthenticationToken
		,b.GoogleSyncRefreshToken
		,dbo.udf_CRM_GetEnvironmentVariable('GoogleSyncConfiguration') AS GoogleSyncConfiguration
	FROM dbo.AppUser a WITH (NOLOCK)
	INNER JOIN dbo.AppUser_GoogleSync b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE b.GoogleSyncEnabled = 1
		AND ISNULL(b.GoogleSyncExpirationDate, 0) <= DATEADD(minute, -10,GetDate())
END
GO


