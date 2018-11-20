SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_CreateExchangeCalendar') IS NOT NULL
	DROP PROCEDURE usp_Utility_CreateExchangeCalendar
GO

CREATE PROCEDURE [dbo].[usp_Utility_CreateExchangeCalendar]
AS
BEGIN
	SELECT a.IdAppUser
		,--CLM-2601
		a.IdAccountGroup
		,dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount) AS IdAccount
		,b.ExchangeSyncAccessToken AS Email
		,a.AuthenticationToken
	FROM dbo.AppUser a WITH (NOLOCK)
	INNER JOIN dbo.AppUser_ExchangeSync b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE b.ExchangeSyncIdCalendar = ''
		AND b.ExchangeSyncEnabled = 'Y'
		AND NOT EXISTS (
			SELECT 1
			FROM dbo.LogFailedExchangeSync WITH (NOLOCK)
			WHERE IdAppUser = a.IdAppUser
				AND SyncType = 10
			)
		-- Removed IdAccount comparison due to EnableSingleAccount Feature
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_CreateExchangeCalendar
	TO [crm]