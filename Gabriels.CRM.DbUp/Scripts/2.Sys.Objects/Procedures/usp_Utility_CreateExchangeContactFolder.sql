SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_CreateExchangeContactFolder] @AuthenticationToken VARCHAR(500) = NULL
	,@SyncProviderType INT = 1
AS
BEGIN
	SELECT a.IdAppUser
		,a.IdAccountGroup
		,dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount) AS IdAccount
		,b.ExchangeSyncAccessToken AS Email
		,a.AuthenticationToken
		,ISNULL(b.ExchangeSyncEnabled, 0) AS ExchangeSyncEnabled
		,b.ExchangeSyncRefreshToken
		,b.ExchangeSyncAccessToken
		,b.ExchangeSyncExpirationDate
		,ISNULL(b.ExchangeServerSyncEnabled, 0) AS ExchangeServerSyncEnabled
		,b.ExchangeServerEmail
		,b.ExchangeServerLogin
		,b.ExchangeServer
		,b.ExchangeServerPassword
		,b.ExchangeAutoSyncEnabled
		,c.IdWebsite
		,c.ClientIdWebSite
	FROM dbo.vw_AppUser_AppUserContexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser_ExchangeSync b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser AND a.DefaultContext = 1
	INNER JOIN Cache_ParentAccounts c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup AND a.IdAccount = c.IdAccount
	WHERE (
			(
				ISNULL(b.ExchangeSyncIdContactFolder, '') = ''
				AND b.ExchangeSyncEnabled = 1
				AND @SyncProviderType = 1
				)
			OR (
				ISNULL(b.ExchangeServerSyncIdContactFolder, '') = ''
				AND b.ExchangeServerSyncEnabled = 1
				AND @SyncProviderType = 3
				)
			)
		AND NOT EXISTS (
			SELECT 1
			FROM dbo.LogFailedExchangeSync WITH (NOLOCK)
			WHERE IdAppuser = a.IdAppUser
				AND SyncType = 20
				AND SyncProviderType = @SyncProviderType
			)
		AND a.AuthenticationToken = @AuthenticationToken
		-- Removed IdAccount comparison due to EnableSingleAccount Feature
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_CreateExchangeContactFolder
	TO [crm]