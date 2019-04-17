SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ResetExchangeSync') IS NOT NULL
	DROP PROCEDURE usp_Utility_ResetExchangeSync
GO

CREATE PROCEDURE [dbo].[usp_Utility_ResetExchangeSync] @AuthenticationToken VARCHAR(MAX)
	,@SyncType INT
	,@RemoveFolder CHAR(1) = 'N'
	,@SyncProviderType INT = 1
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdAgent VARCHAR(50)
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAppUser = IdAppUser
		,@IdAgent = CASE 
			WHEN RecordType = 3
				THEN ''
			ELSE IdRecord
			END
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	IF @SyncType = 10
	BEGIN
		UPDATE dbo.AppUser_ExchangeSync
		SET ExchangeSyncCalendarLastModifiedToken = CASE 
				WHEN @SyncProviderType = 1
					THEN NULL
				ELSE ExchangeSyncCalendarLastModifiedToken
				END
			,ExchangeSyncCalendarLastSyncTimeStamp = CASE 
				WHEN @SyncProviderType = 1
					THEN NULL
				ELSE ExchangeSyncCalendarLastSyncTimeStamp
				END
			,ExchangeSyncIdCalendar = CASE 
				WHEN @RemoveFolder = 'Y'
					AND @SyncProviderType = 1
					THEN ''
				ELSE ExchangeSyncIdCalendar
				END
			,ExchangeServerSyncCalendarLastModifiedToken = CASE 
				WHEN @SyncProviderType = 3
					THEN NULL
				ELSE ExchangeServerSyncCalendarLastModifiedToken
				END
			,ExchangeServerSyncCalendarLastSyncTimeStamp = CASE 
				WHEN @SyncProviderType = 3
					THEN NULL
				ELSE ExchangeServerSyncCalendarLastSyncTimeStamp
				END
			,ExchangeServerSyncIdCalendar = CASE 
				WHEN @RemoveFolder = 'Y'
					AND @SyncProviderType = 3
					THEN ''
				ELSE ExchangeServerSyncIdCalendar
				END
		WHERE IdAppUser = @IdAppUser

		UPDATE Calendar_ExternalSync
		SET ExternalSyncId = NULL
		WHERE IdCalendar IN (
				SELECT IdCalendarEvent
				FROM CalendarEvent WITH (NOLOCK)
				WHERE IdAppUser = @IdAppUser
				)
			AND SyncProviderType = @SyncProviderType
	END
	ELSE IF @SyncType = 20
	BEGIN
		UPDATE dbo.AppUser_ExchangeSync
		SET ExchangeSyncContactFolderLastModifiedToken = CASE 
				WHEN @SyncProviderType = 1
					THEN NULL
				ELSE ExchangeSyncContactFolderLastModifiedToken
				END
			,ExchangeSyncContactFolderLastSyncTimeStamp = CASE 
				WHEN @SyncProviderType = 1
					THEN NULL
				ELSE ExchangeSyncContactFolderLastSyncTimeStamp
				END
			,ExchangeSyncIdContactFolder = CASE 
				WHEN @RemoveFolder = 'Y'
					AND @SyncProviderType = 1
					THEN ''
				ELSE ExchangeSyncIdContactFolder
				END
			,ExchangeServerSyncContactFolderLastModifiedToken = CASE 
				WHEN @SyncProviderType = 3
					THEN NULL
				ELSE ExchangeServerSyncContactFolderLastModifiedToken
				END
			,ExchangeServerSyncContactFolderLastSyncTimeStamp = CASE 
				WHEN @SyncProviderType = 3
					THEN NULL
				ELSE ExchangeServerSyncContactFolderLastSyncTimeStamp
				END
			,ExchangeServerSyncIdContactFolder = CASE 
				WHEN @RemoveFolder = 'Y'
					AND @SyncProviderType = 3
					THEN ''
				ELSE ExchangeServerSyncIdContactFolder
				END
		WHERE IdAppUser = @IdAppUser

		UPDATE Contact_ExternalSync
		SET ExternalSyncId = NULL
		WHERE Idcontact IN (
				SELECT IdContact
				FROM Contact WITH (NOLOCK)
				WHERE IdAccountGroup = @IdAccountGroup
					AND IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)
					AND IdAgent = @IdAgent
				)
			AND SyncProviderType = @SyncProviderType
	END
	ELSE IF @SyncType = 30
	BEGIN
		UPDATE dbo.AppUser_ExchangeSync
		SET ExchangeSyncSentMailFolderLastModifiedToken = CASE 
				WHEN @SyncProviderType = 1
					THEN NULL
				ELSE ExchangeSyncSentMailFolderLastModifiedToken
				END
			,ExchangeSyncSentMailFolderLastSyncTimeStamp = CASE 
				WHEN @SyncProviderType = 1
					THEN NULL
				ELSE ExchangeSyncSentMailFolderLastSyncTimeStamp
				END
			,ExchangeServerSyncSentMailFolderLastModifiedToken = CASE 
				WHEN @SyncProviderType = 3
					THEN NULL
				ELSE ExchangeServerSyncSentMailFolderLastModifiedToken
				END
			,ExchangeServerSyncSentMailFolderLastSyncTimeStamp = CASE 
				WHEN @SyncProviderType = 3
					THEN NULL
				ELSE ExchangeServerSyncSentMailFolderLastSyncTimeStamp
				END
		WHERE IdAppUser = @IdAppUser
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ResetExchangeSync
	TO [crm]