SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessExchangeContact') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessExchangeContact
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessExchangeContact] @AuthenticationToken VARCHAR(200) = NULL
	,@SyncProviderType INT = 1
AS
BEGIN
	SELECT a.IdAgent
		,a.IdAccount
		,a.IdAccountGroup
		,a.IdContact
		,a.NAME
		,ce.Email AS ContactEmail
		,cp.Phone
		,a.Active
		,CONVERT(VARCHAR, a.DateCreated, 20) AS DateCreated
		,au.AuthenticationToken
		,ag.ExchangeSyncAccessToken AS Email
		,ag.ExchangeSyncRefreshToken
		,ag.ExchangeSyncIdContactFolder
		,ag.ExchangeServerSyncIdContactFolder
		,ISNULL(ces.ExternalSyncId, '') AS ExternalSyncId
		,ISNULL(a.DateModified, '') AS DateModified
	FROM dbo.Contact a WITH (NOLOCK)
	LEFT JOIN ContactEmails ce WITH (NOLOCK) ON a.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN ContactPhones cp WITH (NOLOCK) ON a.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	LEFT JOIN Contact_ExternalSync ces WITH (NOLOCK) ON a.IdContact = ces.IdContact
		AND ces.SyncProviderType = @SyncProviderType
	INNER JOIN dbo.AppUser au WITH (NOLOCK) ON a.IdAccountGroup = au.IdAccountGroup
		AND (
			(
				au.IdRecord = a.IdAgent
				AND au.RecordType = 2
				)
			OR (
				au.RecordType = 3
				AND ISNULL(a.IdAgent, '') = ''
				)
			)
		AND a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](au.IdAccountGroup, au.IdAccount)
	INNER JOIN dbo.AppUser_ExchangeSync ag WITH (NOLOCK) ON au.IdAppUser = ag.IdAppUser
	WHERE (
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
		AND au.AuthenticationToken = ISNULL(@AuthenticationToken, au.AuthenticationToken)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessExchangeContact
	TO [crm]