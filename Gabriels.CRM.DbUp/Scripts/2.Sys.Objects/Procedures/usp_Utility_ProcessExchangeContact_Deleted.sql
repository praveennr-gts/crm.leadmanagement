SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_ProcessExchangeContact_Deleted] @IdAppUserContext INT
	,@SyncProviderType INT = 1
AS
BEGIN
	DECLARE @IdAccount INT
		,@AuthenticationToken VARCHAR(500)

	SELECT @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount)
		,@AuthenticationToken = AuthenticationToken
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT a.IdAgent
		,a.IdAccount
		,a.IdAccountGroup
		,a.IdContact
		,ISNULL(a.Firstname, '') + ' ' + ISNULL(a.LastName, '') AS Name
		,'' AS ContactEmail
		,'' AS Phone
		,a.Active
		,CONVERT(VARCHAR, a.DateCreated, 20) AS DateCreated
		,ISNULL(ces.ExternalSyncId, '') AS ExternalSyncId
		,ISNULL(a.DateModified, '') AS DateModified
	FROM dbo.Contact a WITH (NOLOCK)
	LEFT JOIN Contact_ExternalSync ces WITH (NOLOCK) ON a.IdContact = ces.IdContact
		AND ces.SyncProviderType = @SyncProviderType
	INNER JOIN vw_AppUser_AppUserContexts au WITH (NOLOCK) ON a.IdAccountGroup = au.IdAccountGroup
		AND (
			au.IdAgent = a.IdAgent
			AND au.RecordType = 2
			)
		AND a.IdAccount = @IdAccount
	INNER JOIN dbo.AppUser_ExchangeSync ag WITH (NOLOCK) ON au.IdAppUser = ag.IdAppUser
	WHERE a.Active = 0
		AND (
			(
				@SyncProviderType = 1
				AND ag.ExchangeSyncEnabled = 1
				)
			OR (
				ag.ExchangeServerSyncEnabled = 1
				AND @SyncProviderType = 3
				)
			)
		AND (
			(
				@SyncProviderType = 1
				AND ag.ExchangeSyncIdContactFolder <> ''
				)
			OR (
				@SyncProviderType = 3
				AND ag.ExchangeServerSyncIdContactFolder <> ''
				)
			)
		AND au.AuthenticationToken = @AuthenticationToken
		AND au.DefaultContext = 1
END
GO

GRANT EXECUTE
	ON [dbo].[usp_Utility_ProcessExchangeContact_Deleted]
	TO [crm]
GO